namespace PlantWateringTracker.Data;

/// <summary>
/// Комнатное растение и статус его полива.
/// </summary>
public class Plant
{
    public int Id { get; set; }

    /// <summary>Название растения (обязательное).</summary>
    public string PlantName { get; set; } = string.Empty;

    /// <summary>Комната, где стоит растение (обязательное).</summary>
    public string RoomLocation { get; set; } = string.Empty;

    /// <summary>Дата последнего полива.</summary>
    public DateTime LastWatered { get; set; }

    /// <summary>Признак «пора полить».</summary>
    public bool NeedsWater { get; set; }
}
