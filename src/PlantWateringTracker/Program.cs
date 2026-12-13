using Microsoft.EntityFrameworkCore;
using PlantWateringTracker.Data;
using PlantWateringTracker.Forms;

namespace PlantWateringTracker;

internal static class Program
{
    /// <summary>
    /// Главная точка входа приложения. Перед запуском формы применяет миграции,
    /// чтобы файл SQLite и схема всегда были актуальными.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using (var db = new AppDbContext())
        {
            db.Database.Migrate();
        }

        Application.Run(new MainForm());
    }
}
