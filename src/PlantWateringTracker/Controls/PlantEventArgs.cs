using PlantWateringTracker.Data;

namespace PlantWateringTracker.Controls;

/// <summary>
/// Данные о растении, передаваемые карточкой во внешние обработчики.
/// </summary>
public class PlantEventArgs : EventArgs
{
    public PlantEventArgs(Plant plant)
    {
        Plant = plant ?? throw new ArgumentNullException(nameof(plant));
    }

    public Plant Plant { get; }
}
