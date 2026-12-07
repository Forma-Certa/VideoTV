using System.Reflection;
using FormaOS.Api.Extensions;
using FormaOS.Api.Middleware;
using FormaOS.Common.Application;
using FormaOS.Common.Infrastructure;
using FormaOS.Common.Infrastructure.Configuration;
using FormaOS.Common.Presentation.Endpoints;
using FormaOS.Modulo.VideoTV.Infrastructure;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, loggerConfig) => loggerConfig.ReadFrom.Configuration(context.Configuration));
builder.Services.AddSignalR();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();

builder.Configuration.AddModuleConfiguration(builder.Environment.EnvironmentName);

// O upload de vídeo viaja como JSON (bytes em base64), então o limite do Kestrel precisa folgar sobre o tamanho do arquivo.
builder.WebHost.ConfigureKestrel((context, options) =>
{
    long maxUploadMb = context.Configuration.GetValue<long?>("videotv:ModuloConfiguracoes:MaxVideoUploadSizeMB") ?? 100;
    options.Limits.MaxRequestBodySize = maxUploadMb * 1024 * 1024 * 2;
});

Assembly[] moduleApplicationAssemblies = [
    FormaOS.Modulo.VideoTV.Application.AssemblyReference.Assembly,
];

builder.Services.AddApplication(moduleApplicationAssemblies);

string databaseConnectionString = builder.Configuration.GetConnectionStringOrThrow("Database");

builder.Services.AddInfrastructure(databaseConnectionString);
builder.Services.AddHealthChecks().AddNpgSql(databaseConnectionString);

builder.Services.AddVideoTVModulo(builder.Configuration);

builder.Services.AddSwaggerDocumentation();
builder.AddCrossOrigin(builder.Configuration);

WebApplication app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.ApplyMigrations();

// A raiz não tem endpoint; leva para a documentação da API.
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.MapHealthChecks("health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.UseLogContextTraceLogging();
app.UseSerilogRequestLogging();
app.UseCors(CrossOriginExtension.PoliticaCors);
app.UseExceptionHandler();

app.UseAuthentication();
app.UseAuthorization();
app.MapEndpoints();

await app.RunAsync();

internal partial class Program;
