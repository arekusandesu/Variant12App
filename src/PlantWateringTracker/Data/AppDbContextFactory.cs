using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PlantWateringTracker.Data;

/// <summary>
/// Фабрика контекста для команд <c>dotnet ef</c>: позволяет генерировать миграции
/// и обновлять БД без запуска WinForms-приложения.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={AppDbContext.DatabaseFileName}")
            .Options;

        return new AppDbContext(options);
    }
}
