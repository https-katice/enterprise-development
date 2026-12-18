using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DryCleaning.Infrastructure.Data;

/// <summary>Фабрика контекста БД для генерации миграций во время разработки</summary>
public sealed class DryCleaningDbContextFactory : IDesignTimeDbContextFactory<DryCleaningDbContext>
{
    /// <inheritdoc />
    public DryCleaningDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<DryCleaningDbContext>();
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__drycleaningdb")
            ?? throw new InvalidOperationException("Строка подключения 'drycleaningdb' не задана");

        optionsBuilder.UseNpgsql(connectionString);

        return new DryCleaningDbContext(optionsBuilder.Options);
    }
}