using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using TABIBK.Persistence.Context;
namespace TABIBK.Persistence;
public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection s, IConfiguration c)
    {

        s.AddDbContext<ApplicationDbContext>(options =>
                   options.UseSqlServer(
                       c.GetConnectionString("DefaultConnection")));

        return s; 
    }
}