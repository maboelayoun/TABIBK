using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using System;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;
using TABIBK.Domain.Enums;
using TABIBK.Persistence.Context;

namespace TABIBK.Persistence.Seed;

public static class DbSeeder
{
    public static async Task SeedAdminAsync(
        ApplicationDbContext context)
    {
        var adminExists = await context.Users
            .AnyAsync(x => x.Role == UserRole.Admin);

        if (adminExists)
            return;

        var admin = new User
        {
            FullName = "محمود ابوالعيون",

            Email = "admin@tabibk.com",

            PhoneNumber = "99999999",

            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    "Admin@123"),
            CreatedDate=DateTime.Now,
            Role = UserRole.Admin,

            IsVerified = true,

            IsActive = true
        };

        await context.Users.AddAsync(admin);

        await context.SaveChangesAsync();
    }
}