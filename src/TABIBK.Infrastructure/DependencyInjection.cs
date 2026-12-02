using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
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
        return s;
    }
}