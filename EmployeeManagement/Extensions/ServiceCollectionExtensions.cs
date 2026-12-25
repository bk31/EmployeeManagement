using EmployeeManagement.Domain.Models;
using EmployeeManagement.RepositoryLayer.Database;
using EmployeeManagement.RepositoryLayer.Interfaces;
using EmployeeManagement.RepositoryLayer.Repositories;
using EmployeeManagement.ServiceLayer.Interfaces;
using EmployeeManagement.ServiceLayer.Services;
using EmployeeManagement.WebAPI.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace EmployeeManagement.WebAPI.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddEmployeeManagement(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IAuthUserRepository, AuthUserRepository>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IPasswordHasher<AuthUser>, PasswordHasher<AuthUser>>();
            services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
            services.AddSingleton<IJwtTokenService, JwtTokenService>();
            return services;
        }
    }

}
