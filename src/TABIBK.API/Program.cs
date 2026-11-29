using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TABIBK.Application;
using TABIBK.Infrastructure;
using TABIBK.Persistence;

var b=WebApplication.CreateBuilder(args);
b.Services.AddApplication(); 
b.Services.AddPersistence(b.Configuration);
b.Services.AddInfrastructure(b.Configuration);
b.Services.AddControllers();
b.Services.AddEndpointsApiExplorer();
b.Services.AddSwaggerGen();
var app=b.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapControllers();
app.Run();