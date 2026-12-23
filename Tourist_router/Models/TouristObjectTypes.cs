namespace TouristRouteManager.Models;

// 1. Вершина
public class Peak : TouristObject
{
    public int ElevationMeters { get; set; } // Высота над уровнем моря

    public Peak() { }
    public Peak(string name, string locationArea, string description, int elevationMeters)
        : base(name, locationArea, description)
    {
        ElevationMeters = elevationMeters > 0 ? elevationMeters : 0;
    }

    public override int CalculateStopTimeMinutes() => 20; // Подъём, отдых и фото на вершине

    public override string GetInfo() =>
        $"[Вершина, {ElevationMeters} м] {base.GetInfo()}";
}

// 2. Ключ / Родник
public class Spring : TouristObject
{
    public bool IsDrinkable { get; set; } // Питьевая ли вода

    public Spring() { }
    public Spring(string name, string locationArea, string description, bool isDrinkable)
        : base(name, locationArea, description)
    {
        IsDrinkable = isDrinkable;
    }

    public override int CalculateStopTimeMinutes() => 5; // Набрать воды и умыться

    public override string GetInfo() =>
        $"[Ключ/Родник] {base.GetInfo()} | Вода: {(IsDrinkable ? "питьевая" : "техническая")}";
}

// 3. Видовая точка
public class Viewpoint : TouristObject
{
    public string PanoramaDirection { get; set; } = string.Empty; // Например: "На море и хребет"

    public Viewpoint() { }
    public Viewpoint(string name, string locationArea, string description, string panoramaDirection)
        : base(name, locationArea, description)
    {
        PanoramaDirection = panoramaDirection;
    }

    public override int CalculateStopTimeMinutes() => 10; // Осмотр и фото на видовой точке

    public override string GetInfo() =>
        $"[Видовая] {base.GetInfo()} | Обзор: {PanoramaDirection}";
}

// 4. Место отдыха
public class RestArea : TouristObject
{
    public bool HasCampfirePlace { get; set; } // Есть ли кострище/мангал

    public RestArea() { }
    public RestArea(string name, string locationArea, string description, bool hasCampfirePlace)
        : base(name, locationArea, description)
    {
        HasCampfirePlace = hasCampfirePlace;
    }

    public override int CalculateStopTimeMinutes() => 30; // Перекус и отдых на привале

    public override string GetInfo() =>
        $"[Место отдыха] {base.GetInfo()} | Кострище: {(HasCampfirePlace ? "да" : "нет")}";
}

