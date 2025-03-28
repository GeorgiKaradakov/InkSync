using InkSync.Application.Abstraction;
using InkSync.Application.Services;
using InkSync.Domain.Repositories;
using InkSync.Infrastructure.Hubs;
using InkSync.Infrastructure.Repositories;

DotNetEnv.Env.Load("../../InkSync.Infrastructure/.env.local");
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();

//Add application services
builder.Services.AddScoped<IWhiteBoardStateService, WhiteBoardStateService>();
builder.Services.AddScoped<IUserService, UserService>();

//Add Domain Repositories
builder.Services.AddScoped<IWhiteBoardStateRepository, WhiteBoardStateRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseCors();

app.MapHub<WhiteBoardHub>("/whiteboard-hub");

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(name: "default", pattern: "{controller=Auth}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
