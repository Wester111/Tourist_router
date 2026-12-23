using TouristRouteManager.Models;

namespace TouristRouteManager.Services;

/// <summary>
/// Управление справочником туристических точек.
/// </summary>
public class ObjectService
{
    private readonly List<TouristObject> _objects = new();

    public IReadOnlyList<TouristObject> GetAll() => _objects.AsReadOnly();

    public TouristObject? GetById(Guid id) => _objects.FirstOrDefault(o => o.Id == id);

    public void Add(TouristObject touristObject)
    {
        if (touristObject == null)
            throw new ArgumentNullException(nameof(touristObject));

        if (string.IsNullOrWhiteSpace(touristObject.Name))
            throw new ArgumentException("Название точки не может быть пустым.", nameof(touristObject));

        if (_objects.Any(o => o.Id == touristObject.Id))
            throw new InvalidOperationException("Точка с таким идентификатором уже существует.");

        _objects.Add(touristObject);
    }

    public bool Remove(Guid id)
    {
        var touristObject = GetById(id);
        return touristObject != null && _objects.Remove(touristObject);
    }

    public IEnumerable<TouristObject> SearchByName(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return _objects.AsEnumerable();

        return _objects.Where(o =>
            o.Name.Contains(query.Trim(), StringComparison.CurrentCultureIgnoreCase) ||
            o.LocationArea.Contains(query.Trim(), StringComparison.CurrentCultureIgnoreCase));
    }

    public void ReplaceAll(IEnumerable<TouristObject> objects)
    {
        if (objects == null)
            throw new ArgumentNullException(nameof(objects));

        _objects.Clear();
        foreach (var obj in objects)
        {
            if (obj != null && !_objects.Any(o => o.Id == obj.Id))
                _objects.Add(obj);
        }
    }
}
