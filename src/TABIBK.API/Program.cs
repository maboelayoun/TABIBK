using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.IO;
using System.Security.Claims;
using System.Text;
using TABIBK.API.Middleware;
using TABIBK.Application;
using TABIBK.Infrastructure;
using TABIBK.Persistence;
using TABIBK.Persistence.Context;
using TABIBK.Persistence.Seed;

var b=WebApplication.CreateBuilder(args);
b.Services.AddApplication(); 
b.Services.AddPersistence(b.Configuration);
b.Services.AddInfrastructure(b.Configuration);
b.Services.AddControllers();
b.Services.AddEndpointsApiExplorer();
b.Services.AddSwaggerGen();
#region logs
b.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services);
});

#endregion
#region jwtSettings
var jwtSettings =
    b.Configuration
        .GetSection("JwtSettings");

var secretKey =
    jwtSettings["SecretKey"];

b.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,

                ValidateAudience = true,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,

                ValidIssuer =
                    jwtSettings["Issuer"],

                ValidAudience =
                    jwtSettings["Audience"],

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(
                            secretKey!)),
                NameClaimType = ClaimTypes.Name,
                RoleClaimType = ClaimTypes.Role
            };
    });
#endregion 

var app =b.Build();
app.UseSerilogRequestLogging();

app.UseMiddleware<GlobalExceptionHandler>();
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await DbSeeder.SeedAdminAsync(context);
}
var webRoot = Path.Combine(
    app.Environment.ContentRootPath,
    "wwwroot");

Directory.CreateDirectory(webRoot);
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseAuthentication();
app.UseAuthorization();
//app.UseMiddleware<ExceptionMiddleware>();
app.UseStaticFiles();
app.MapControllers();
app.Run();