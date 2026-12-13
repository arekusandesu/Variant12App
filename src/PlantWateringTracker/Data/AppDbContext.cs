using Microsoft.EntityFrameworkCore;

namespace PlantWateringTracker.Data;

/// <summary>
/// Контекст EF Core для SQLite-базы с растениями.
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>Имя файла базы данных рядом с исполняемым файлом.</summary>
    public const string DatabaseFileName = "plants.db";

    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>Полный путь к файлу базы данных приложения.</summary>
    public static string DatabasePath => Path.Combine(AppContext.BaseDirectory, DatabaseFileName);

    public DbSet<Plant> Plants => Set<Plant>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite($"Data Source={DatabasePath}");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Plant>(entity =>
        {
            entity.ToTable("Plants");
            entity.HasKey(p => p.Id);

            entity.Property(p => p.PlantName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.RoomLocation)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.LastWatered)
                .IsRequired();

            entity.Property(p => p.NeedsWater)
                .IsRequired();
        });
    }
}
