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
        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=drycleaningdb;Username=postgres;Password=postgres");

        return new DryCleaningDbContext(optionsBuilder.Options);
    }
}