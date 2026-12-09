using Api.Modules;
using Application;
using Application.Common.Settings;
using Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var settings = builder.Configuration.Get<ApplicationSettings>()
               ?? throw new InvalidOperationException("Application settings are missing");
// Add services to the container.
builder.Services.AddApplicationServices(); 
builder.Services.AddInfrastructureServices(settings);
builder.Services.SetupServices(); 

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

await app.InitialiseDatabaseAsync();

app.UseCors();

app.MapControllers();

app.Run();

public partial class Program;
