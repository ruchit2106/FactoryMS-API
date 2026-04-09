using System.Text;
using FactoryMS.Application.Interfaces.Repositories;
using FactoryMS.Application.Interfaces.Services;
using FactoryMS.Application.Mappings;
using FactoryMS.Application.Services;
using FactoryMS.Application.Validators.Auth;
using FactoryMS.Infrastructure.Data;
using FactoryMS.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace FactoryMS.API;

public static class StartupConfig
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
         // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IFurnaceRepository, FurnaceRepository>();
        services.AddScoped<ICoilOrderRepository, CoilOrderRepository>();

        // Services
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICompanyService, CompanyService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IFurnaceService, FurnaceService>();
        services.AddScoped<ICoilOrderService, CoilOrderService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IScheduleService, ScheduleService>();

        return services;
        
    }

    public static IApplicationBuilder SeedDatabase(this IApplicationBuilder app, IConfiguration configuration)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<FactoryDbContext>();

        if (!db.Users.Any())
        {
            db.Users.Add(new FactoryMS.Domain.Entities.User
            {
                Name = configuration["Owner:Name"]!,
                Email = configuration["Owner:Email"]!,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(configuration["Owner:DefaultPassword"]!),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            db.SaveChanges();
        }

        return app;
    }

    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<FactoryDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("Factory"),
                sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null
                    );
                });
        });

        return services;
    }

}
