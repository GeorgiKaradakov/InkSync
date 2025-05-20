using System.Text;
using InkSync.Application.Abstraction;
using InkSync.Application.Services;
using InkSync.Domain.Repositories;
using InkSync.Infrastructure.Hubs;
using InkSync.Infrastructure.MiddleWare;
using InkSync.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using Microsoft.IdentityModel.Tokens;

DotNetEnv.Env.LoadMulti(new[] { "../../InkSync.Infrastructure/.env.infra", "./.env.present" });
var builder = WebApplication.CreateBuilder(args);

//add jwt bearer
builder
    .Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = true;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = Environment.GetEnvironmentVariable("Issuer"),

            ValidateAudience = true,
            ValidAudience = Environment.GetEnvironmentVariable("Audience"),

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("SecretKey"))
            ),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
        };
    });

builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();

//Add application services
builder.Services.AddScoped<IWhiteBoardStateService, WhiteBoardStateService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IWhiteboardService, WhiteboardService>();
builder.Services.AddScoped<IInviteService, InviteService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

//Add Domain Repositories
builder.Services.AddScoped<IWhiteBoardStateRepository, WhiteBoardStateRepository>();
builder.Services.AddScoped<ITokenRepository, TokenRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IWhiteboardRepository, WhiteboardRepository>();
builder.Services.AddScoped<IInviteRepository, InviteRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();

//user id provider
builder.Services.AddSingleton<IUserIdProvider, JwtIDProvider>();

//session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseCors();

app.MapHub<WhiteBoardHub>("/whiteboard-hub");
app.MapHub<NotificationHub>("/notification-hub");

app.UseSession();
app.UseMiddleware<RefreshTokensMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(name: "default", pattern: "{controller=MyWhiteboards}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
