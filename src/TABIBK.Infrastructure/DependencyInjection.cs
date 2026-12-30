using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using TABIBK.Application.Interfaces;
using TABIBK.Infrastructure.Configurations;
using TABIBK.Infrastructure.Services;

namespace TABIBK.Infrastructure;


public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection s, IConfiguration c) {
        s.Configure<EmailSettings>(
        c.GetSection("EmailSettings"));

        s.AddScoped<IEmailService,
            EmailService>();
        s.AddScoped<IEmailTemplateService,EmailTemplateService>();
        s.Configure<JwtSettings>(
     c.GetSection("JwtSettings"));

        s.AddScoped<IJwtTokenService,
            JwtTokenService>();
        #region saving files to wwwroot folder
        s.AddScoped<IFileStorageService>(sp =>
        {
            var environment = sp.GetRequiredService<IWebHostEnvironment>();

            return new FileStorageService(
                environment.WebRootPath
                    ?? Path.Combine(environment.ContentRootPath, "wwwroot"));
        });
        #endregion
        s.AddHttpContextAccessor();

        s.AddScoped<
            ICurrentUserService,
            CurrentUserService>();
        return s;
    }
}