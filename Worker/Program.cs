using Infrastructure.Messaging.Configuration;
using Infrastructure.Persistence;
using Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);
var env = builder.Environment;
builder.Configuration.Sources.Clear();
builder.Configuration
    .SetBasePath(env.ContentRootPath)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddJsonFile("AppSettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"AppSettings.{env.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables()
    .AddCommandLine(args);
var services = builder.Services;
var configuration = builder.Configuration;

services.AddDatabase(configuration);
services.AddS3Service(configuration);
services.AddPictureService();
services.AddMassTransitConsumer(configuration);

var app = builder.Build();
app.MapGet("/health", () => "OK");
app.Run();
