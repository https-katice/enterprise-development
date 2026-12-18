using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Infrastructure.Data;

/// <summary>Инициализатор базы данных PostgreSQL</summary>
public static class DbInitializer
{
    /// <summary>Применяет все неприменённые миграции EF Core</summary>
    /// <param name="dbContext">Контекст базы данных</param>
    /// <param name="cancellationToken">Токен отмены операции</param>
    public static async Task InitializeAsync(
        DryCleaningDbContext dbContext,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);
    }
}