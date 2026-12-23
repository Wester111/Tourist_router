using System.Text.Json.Serialization;

namespace TouristRouteManager.Models;

// Полиморфная сериализация для 4 типов точек маршрута
[JsonDerivedType(typeof(Peak), typeDiscriminator: "peak")]
[JsonDerivedType(typeof(Spring), typeDiscriminator: "spring")]
[JsonDerivedType(typeof(Viewpoint), typeDiscriminator: "viewpoint")]
[JsonDerivedType(typeof(RestArea), typeDiscriminator: "rest_area")]
[JsonDerivedType(typeof(Trailhead), typeDiscriminator: "trailhead")]
public abstract class TouristObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string LocationArea { get; set; } = string.Empty; // Хребет, урочище или район
    public string Description { get; set; } = string.Empty;

    protected TouristObject() { }

    protected TouristObject(string name, string locationArea, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название точки не может быть пустым.");

        Name = name;
        LocationArea = locationArea;
        Description = description;
    }

    // Полиморфный метод: время стоянки/осмотра на точке (в минутах)
    public abstract int CalculateStopTimeMinutes();

    public virtual string GetInfo()
    {
        return $"{Name} ({LocationArea}) — остановка ~{CalculateStopTimeMinutes()} мин.";
    }
}

