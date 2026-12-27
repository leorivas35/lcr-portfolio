using LCR_API.Common;
using LCR_Application;
using LCR_Infrastructure;
using LCR_Infrastructure.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Configuration. CreateBuilder already reads appsettings.json, appsettings.{Environment}.json,
// user secrets (Development), environment variables (App Service app settings and the
// SQLCONNSTR_ / SQLAZURECONNSTR_ / ... connection string prefixes) and the command line.
// This adds Azure App Configuration and Azure Key Vault when their addresses are configured.
builder.Configuration.AddAzureConfigurationSources(builder.Environment);

// Application: handlers and validators, run by MediatR inside the logging and validation behaviors.
builder.Services.AddApplication();
// Infrastructure: DbContext, repositories, file store, Identity, JWT issuing, secret provider.
builder.Services.AddInfrastructure(builder.Configuration);
// API: controllers, upload limits, JWT validation, CORS for Angular, OpenAPI.
builder.Services
    .AddApiCore()
    .AddApiAuthentication()
    .AddApiCors()
    .AddApiOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();

    // Swagger UI at /swagger, reading the built-in OpenAPI document.
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "LCR API v1");
        options.EnablePersistAuthorization();
    });
}
else
{
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseCors(CorsSettings.PolicyName);
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

/// <summary>Lets test projects reach the entry point (WebApplicationFactory&lt;Program&gt;).</summary>
public partial class Program;
