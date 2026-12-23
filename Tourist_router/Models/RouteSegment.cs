namespace TouristRouteManager.Models;

/// <summary>
/// Участок маршрута между двумя соседними туристическими точками.
/// </summary>
public class RouteSegment
{
    private double _distanceKm;

    public TouristObject From { get; set; } = null!;
    public TouristObject To { get; set; } = null!;

    public double DistanceKm
    {
        get => _distanceKm;
        set
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
                throw new ArgumentException("Расстояние между точками должно быть больше нуля.");

            _distanceKm = value;
        }
    }

    // Конструктор без параметров нужен для десериализации JSON
    public RouteSegment() { }

    public RouteSegment(TouristObject from, TouristObject to, double distanceKm)
    {
        From = from ?? throw new ArgumentNullException(nameof(from));
        To = to ?? throw new ArgumentNullException(nameof(to));
        DistanceKm = distanceKm;
    }
}
