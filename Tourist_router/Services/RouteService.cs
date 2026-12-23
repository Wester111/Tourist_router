using TouristRouteManager.Models;

namespace TouristRouteManager.Services;

public enum RouteSortField
{
    Name = 1,
    Distance = 2,
    Duration = 3,
    Points = 4
}

/// <summary>
/// Бизнес-логика работы с маршрутами: создание, поиск, сортировка.
/// </summary>
public class RouteService
{
    private readonly List<TouristRoute> _routes = new();

    public IReadOnlyList<TouristRoute> GetAll() => _routes.AsReadOnly();

    public TouristRoute? GetById(Guid id) => _routes.FirstOrDefault(r => r.Id == id);

    public TouristRoute CreateRoute(string name, TravelMode mode, TouristObject startPoint)
    {
        if (startPoint == null)
            throw new ArgumentNullException(nameof(startPoint));

        var route = new TouristRoute(name, mode);
        route.AddPoint(startPoint);
        _routes.Add(route);
        return route;
    }

    public void AddPoint(Guid routeId, TouristObject point, double distanceKm)
    {
        var route = GetRouteOrThrow(routeId);
        route.AddPoint(point, distanceKm);
    }

    public bool RemoveRoute(Guid routeId)
    {
        var route = GetRouteOrThrow(routeId);
        return _routes.Remove(route);
    }

    /// <summary>Проверяет, используется ли точка хотя бы в одном маршруте.</summary>
    public bool IsObjectUsed(Guid objectId)
    {
        return _routes.Any(r => r.GetAllPoints().Any(p => p.Id == objectId));
    }

    /// <summary>
    /// Поиск маршрутов по названию, начальной/конечной точке и наличию точки.
    /// Все заданные условия объединяются по логическому И.
    /// </summary>
    public IEnumerable<TouristRoute> Search(
        string? name = null,
        Guid? startPointId = null,
        Guid? endPointId = null,
        Guid? containsPointId = null)
    {
        IEnumerable<TouristRoute> result = _routes;

        if (!string.IsNullOrWhiteSpace(name))
        {
            string query = name.Trim();
            result = result.Where(r => r.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase));
        }

        if (startPointId.HasValue)
        {
            Guid id = startPointId.Value;
            result = result.Where(r =>
            {
                var points = r.GetAllPoints();
                return points.Count > 0 && points[0].Id == id;
            });
        }

        if (endPointId.HasValue)
        {
            Guid id = endPointId.Value;
            result = result.Where(r =>
            {
                var points = r.GetAllPoints();
                return points.Count > 0 && points[^1].Id == id;
            });
        }

        if (containsPointId.HasValue)
        {
            Guid id = containsPointId.Value;
            result = result.Where(r => r.GetAllPoints().Any(p => p.Id == id));
        }

        return result.ToList();
    }

    /// <summary>Сортировка маршрутов по выбранному полю.</summary>
    public List<TouristRoute> Sort(IEnumerable<TouristRoute> routes, RouteSortField field, bool descending = false)
    {
        if (routes == null)
            throw new ArgumentNullException(nameof(routes));

        return field switch
        {
            RouteSortField.Name => descending
                ? routes.OrderByDescending(r => r.Name, StringComparer.CurrentCultureIgnoreCase).ToList()
                : routes.OrderBy(r => r.Name, StringComparer.CurrentCultureIgnoreCase).ToList(),
            RouteSortField.Distance => descending
                ? routes.OrderByDescending(r => r.GetTotalDistanceKm()).ToList()
                : routes.OrderBy(r => r.GetTotalDistanceKm()).ToList(),
            RouteSortField.Duration => descending
                ? routes.OrderByDescending(r => r.GetEstimatedTotalTime()).ToList()
                : routes.OrderBy(r => r.GetEstimatedTotalTime()).ToList(),
            RouteSortField.Points => descending
                ? routes.OrderByDescending(r => r.GetAllPoints().Count).ToList()
                : routes.OrderBy(r => r.GetAllPoints().Count).ToList(),
            _ => routes.ToList()
        };
    }

    public void ReplaceAll(IEnumerable<TouristRoute> routes)
    {
        if (routes == null)
            throw new ArgumentNullException(nameof(routes));

        _routes.Clear();
        foreach (var route in routes)
        {
            if (route != null && _routes.All(r => r.Id != route.Id))
                _routes.Add(route);
        }
    }

    private TouristRoute GetRouteOrThrow(Guid routeId)
    {
        return GetById(routeId)
               ?? throw new KeyNotFoundException("Маршрут с указанным идентификатором не найден.");
    }
}
