using Microsoft.Extensions.Configuration; 
using Microsoft.Extensions.DependencyInjection;
namespace TABIBK.Persistence;
public static class DependencyInjection { 
    public static IServiceCollection AddPersistence(this IServiceCollection s,IConfiguration c){ return s; }
}