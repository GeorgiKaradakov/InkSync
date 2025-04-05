using InkSync.Application.Abstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace InkSync.Infrastructure.MiddleWare;

public class RefreshTokensMiddleware
{
    private readonly RequestDelegate _next;

    public RefreshTokensMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        var token = context.Session.GetString("access_token");

        if (!string.IsNullOrEmpty(token))
        {
            var tokenService = context.RequestServices.GetRequiredService<ITokenService>();

            if (tokenService.ValidateJwt(token) is null)
            {
                var refreshToken = context.Request.Cookies["refresh_token"];
                if (!string.IsNullOrEmpty(refreshToken))
                {
                    try
                    {
                        var refreshed = await tokenService.RefreshTokensAsync(refreshToken);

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
                    }
                    catch (System.Exception) { }
                }
            }
        }

        await _next(context);
    }
}
