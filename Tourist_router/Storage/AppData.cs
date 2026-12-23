using TouristRouteManager.Models;

namespace TouristRouteManager.Storage;

/// <summary>
/// Набор данных приложения, который сохраняется между запусками.
/// </summary>
public sealed class AppData
{
    public List<TouristObject> Objects { get; set; } = new();
    public List<TouristRoute> Routes { get; set; } = new();
}
