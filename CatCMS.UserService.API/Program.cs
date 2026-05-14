using CatCMS.UserService.API.Middleware;
using CatCMS.UserService.Application.Interfaces;
using AppServices = CatCMS.UserService.Application.Services;
using CatCMS.UserService.Domain.Interfaces;
using CatCMS.UserService.Infrastructure.Persistence;
using CatCMS.UserService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CatCMS.UserService.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Controllers
        builder.Services.AddControllers();

        // Swagger
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // DbContext
        builder.Services.AddDbContext<UserDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

        // Repositories & Services
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<IUserService, AppServices.UserService>();

        // Exception Handler
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddProblemDetails();

        var app = builder.Build();

        // Middleware
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseExceptionHandler();
        app.UseHttpsRedirection();
        app.MapControllers();

        // Auto migrate
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<UserDbContext>();
            db.Database.Migrate();
        }

        app.Run();
    }
}