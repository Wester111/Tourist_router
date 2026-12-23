namespace TouristRouteManager.Models;

/// <summary>
/// Туристический маршрут: стартовая точка и последовательность участков пути.
/// </summary>
public class TouristRoute
{
    private const double WalkingSpeedKmH = 4.5;
    private const double BicycleSpeedKmH = 15.0;

    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public TravelMode Mode { get; set; } = TravelMode.Walking;

    public TouristObject? StartPoint { get; set; }
    public List<RouteSegment> Segments { get; set; } = new();

    // Конструктор без параметров нужен для десериализации JSON
    public TouristRoute() { }

    public TouristRoute(string name, TravelMode mode)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название маршрута не может быть пустым.", nameof(name));

        Name = name.Trim();
        Mode = mode;
    }

    /// <summary>
    /// Добавляет точку в маршрут. Первая точка становится стартовой,
    /// для каждой следующей обязательно указывается расстояние от предыдущей.
    /// </summary>
    public void AddPoint(TouristObject point, double? distanceKm = null)
    {
        if (point == null)
            throw new ArgumentNullException(nameof(point));

        if (StartPoint == null)
        {
            StartPoint = point;
            return;
        }

        if (distanceKm == null)
            throw new ArgumentException("Для новой точки нужно указать расстояние от предыдущей.", nameof(distanceKm));

        var from = GetLastPoint()!;
        Segments.Add(new RouteSegment(from, point, distanceKm.Value));
    }

    /// <summary>Общая протяжённость маршрута в километрах.</summary>
    public double GetTotalDistanceKm()
    {
        return Math.Round(Segments.Sum(s => s.DistanceKm), 2);
    }

    /// <summary>Ходовое время без учёта остановок на точках.</summary>
    public TimeSpan GetTravelTime()
    {
        double speedKmH = Mode switch
        {
            TravelMode.Walking => WalkingSpeedKmH,
            TravelMode.Bicycle => BicycleSpeedKmH,
            _ => WalkingSpeedKmH
        };

        double travelMinutes = (GetTotalDistanceKm() / speedKmH) * 60;
        return TimeSpan.FromMinutes(Math.Round(travelMinutes));
    }

    /// <summary>Суммарное время остановок/осмотра на всех точках маршрута.</summary>
    public TimeSpan GetStopTime()
    {
        int stopMinutes = GetAllPoints().Sum(p => p.CalculateStopTimeMinutes());
        return TimeSpan.FromMinutes(stopMinutes);
    }

    /// <summary>Оценка общего времени прохождения: дорога + привалы на точках.</summary>
    public TimeSpan GetEstimatedTotalTime()
    {
        return GetTravelTime() + GetStopTime();
    }

    /// <summary>Все точки маршрута в порядке посещения.</summary>
    public List<TouristObject> GetAllPoints()
    {
        var points = new List<TouristObject>();

        if (StartPoint != null)
            points.Add(StartPoint);

        points.AddRange(Segments.Select(s => s.To));
        return points;
    }

    private TouristObject? GetLastPoint()
    {
        if (Segments.Count > 0)
            return Segments[^1].To;

        return StartPoint;
    }
}
