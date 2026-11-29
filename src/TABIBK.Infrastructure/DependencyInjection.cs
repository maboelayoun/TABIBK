using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace TABIBK.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection s, IConfiguration c) { return s; }
}