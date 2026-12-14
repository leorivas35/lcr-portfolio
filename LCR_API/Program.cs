using LCR_Application;
using LCR_Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Application: handlers and validators, wrapped in the logging and validation decorators.
builder.Services.AddApplication();
// Infrastructure: DbContext, repositories, unit of work, read services, file storage and Identity.
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
