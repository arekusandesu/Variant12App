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
        // Используем тот же файл БД, что и работающее приложение: он лежит рядом
        // со сборкой проекта, откуда dotnet-ef загружает контекст.
        var assemblyDirectory = Path.GetDirectoryName(typeof(AppDbContextFactory).Assembly.Location);
        if (string.IsNullOrEmpty(assemblyDirectory))
        {
            assemblyDirectory = Directory.GetCurrentDirectory();
        }

        var databasePath = Path.Combine(assemblyDirectory, AppDbContext.DatabaseFileName);

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={databasePath}")
            .Options;

        return new AppDbContext(options);
    }
}
