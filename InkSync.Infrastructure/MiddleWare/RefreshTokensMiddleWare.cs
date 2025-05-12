using InkSync.Application.Abstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace InkSync.Infrastructure.MiddleWare;

public class RefreshTokensMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly string[] SkipPaths = new[]
    {
        "/auth",
        // "/mywhiteboards",
        // "/invitationpage",
        // "/whiteboard",
        "/css",
        "/js",
        "/assets",
    };

    public RefreshTokensMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine("[Middleware] Running RefreshTokensMiddleware...");

        var path = context.Request.Path.Value?.ToLower();
        // if (path is not null && (path == "/" || SkipPaths.Any(x => path.StartsWith(x))))
        if (path is not null && SkipPaths.Any(x => path.StartsWith(x)))
        {
            Console.WriteLine($"[Middleware] Skipping path -> {path}");
            await _next(context);
            return;
        }

        var token = context.Session.GetString("access_token");
        bool isChanged = false;
        if (string.IsNullOrEmpty(token))
        {
            Console.WriteLine("[Middleware] No access token in session.");
            context.Response.Redirect(
                $"/Auth?returnUrl={Uri.EscapeDataString(context.Request.Path + context.Request.QueryString)}"
            );
            return;
        }

        var tokenService = context.RequestServices.GetRequiredService<ITokenService>();

        if (tokenService.ValidateJwt(token) == null)
        {
            Console.WriteLine("[Middleware] Access token invalid or expired.");
            var refreshToken = context.Request.Cookies["refresh_token"];

            if (!string.IsNullOrEmpty(refreshToken))
            {
                try
                {
                    Console.WriteLine("[Middleware] Trying to refresh token...");
                    var refreshed = await tokenService.RefreshTokensAsync(refreshToken, token);
                    context.Session.SetString("access_token", refreshed.AccessToken);
                    context.Response.Cookies.Append(
                        "refresh_token",
                        refreshed.RefreshToken,
                        new CookieOptions
                        {
                            HttpOnly = true,
                            Secure = true,
                            SameSite = SameSiteMode.Strict,
                            Expires = refreshed.ExpiresAt,
                        }
                    );

                    context.Request.Headers["Authorization"] = $"Bearer {refreshed.AccessToken}";
                    isChanged = true;
                    Console.WriteLine("[Middleware] Token refreshed successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Middleware] Token refresh failed: {ex.Message}");
                    context.Response.Redirect(
                        $"/Auth?returnUrl={Uri.EscapeDataString(context.Request.Path + context.Request.QueryString)}"
                    );
                    return;
                }
            }
            else
            {
                Console.WriteLine("[Middleware] No refresh token in cookies.");
                context.Response.Redirect(
                    $"/Auth?returnUrl={Uri.EscapeDataString(context.Request.Path + context.Request.QueryString)}"
                );
                return;
            }
        }

        if (!isChanged)
        {
            context.Request.Headers["Authorization"] = $"Bearer {token}";
        }

        await _next(context);
    }
}
