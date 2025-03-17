using InkSync.Application.Abstraction;
using InkSync.Application.Services;
using InkSync.Domain.Repositories;
using InkSync.Infrastructure.Hubs;
using InkSync.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();

//Add application services
builder.Services.AddScoped<IWhiteBoardStateService, WhiteBoardStateService>();

//Add Domain Repositories
builder.Services.AddScoped<IWhiteBoardStateRepository, WhiteBoardStateRepository>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder
            .WithOrigins("http://localhost:5170")
            .AllowAnyHeader()
            .WithMethods("GET", "POST")
            .SetIsOriginAllowed((host) => true)
            .AllowCredentials();
    });
});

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

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
