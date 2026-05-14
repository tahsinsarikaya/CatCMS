using CatCMS.ContentService.API.Middleware;
using CatCMS.ContentService.Application.Interfaces;
using AppServices = CatCMS.ContentService.Application.Services;
using CatCMS.ContentService.Domain.Interfaces;
using CatCMS.ContentService.Infrastructure.Persistence;
using CatCMS.ContentService.Infrastructure.Repositories;
using CatCMS.ContentService.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace CatCMS.ContentService.API
{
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
            builder.Services.AddDbContext<ContentDbContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

            // HttpClient for UserValidationService
            builder.Services.AddHttpClient<IUserValidationService, UserValidationService>(client =>
            {
                client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:UserService"]!);
            });

            // Repositories & Services
            builder.Services.AddScoped<IContentRepository, ContentRepository>();
            builder.Services.AddScoped<IContentService, AppServices.ContentService>();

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
                var db = scope.ServiceProvider.GetRequiredService<ContentDbContext>();
                db.Database.Migrate();
            }

            app.Run();
        }
    }
}