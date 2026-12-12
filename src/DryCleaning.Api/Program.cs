using DryCleaning.Application;
using DryCleaning.Infrastructure;
using DryCleaning.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using DryCleaning.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("drycleaningdb")
    ?? throw new InvalidOperationException("Строка подключения 'drycleaningdb' не найдена.");

builder.Services.AddPostgresInfrastructure(connectionString);
builder.Services.AddApplication();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DryCleaningDbContext>();
    await DbInitializer.InitializeAsync(dbContext);
}

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "DryCleaning API v1"));
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();