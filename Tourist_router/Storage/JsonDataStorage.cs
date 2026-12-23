using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TouristRouteManager.Models;

namespace TouristRouteManager.Storage;

/// <summary>
/// Сохранение и загрузка данных в JSON-файл.
/// Маршруты хранятся через идентификаторы точек, чтобы не дублировать объекты
/// и корректно восстанавливать ссылки между ними.
/// </summary>
public class JsonDataStorage : IDataStorage
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly string _filePath;

    public JsonDataStorage(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Путь к файлу данных не может быть пустым.", nameof(filePath));

        _filePath = Path.GetFullPath(filePath);
    }

    public string FilePath => _filePath;

    public AppData Load()
    {
        if (!File.Exists(_filePath))
            return new AppData();

        try
        {
            string json = File.ReadAllText(_filePath, Encoding.UTF8);
            StorageModel? model = JsonSerializer.Deserialize<StorageModel>(json, Options);
            return model == null ? new AppData() : Rehydrate(model);
        }
        catch (JsonException ex)
        {
            throw new DataStorageException($"Файл данных повреждён или имеет неверный формат: {_filePath}", ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataStorageException($"Не удалось прочитать файл данных: {_filePath}", ex);
        }
    }

    public void Save(AppData data)
    {
        if (data == null)
            throw new ArgumentNullException(nameof(data));

        try
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            var model = new StorageModel
            {
                Objects = data.Objects.ToList(),
                Routes = data.Routes.Select(ToRouteRecord).ToList()
            };

            string json = JsonSerializer.Serialize(model, Options);
            string tempPath = _filePath + ".tmp";
            File.WriteAllText(tempPath, json, new UTF8Encoding(false));
            File.Move(tempPath, _filePath, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            throw new DataStorageException($"Не удалось сохранить данные в файл: {_filePath}", ex);
        }
    }

    private static RouteRecord ToRouteRecord(TouristRoute route)
    {
        var points = route.GetAllPoints();
        return new RouteRecord
        {
            Id = route.Id,
            Name = route.Name,
            Mode = route.Mode,
            PointIds = points.Select(p => p.Id).ToList(),
            Distances = route.Segments.Select(s => s.DistanceKm).ToList()
        };
    }

    private static AppData Rehydrate(StorageModel model)
    {
        var objects = new List<TouristObject>();
        var byId = new Dictionary<Guid, TouristObject>();

        foreach (var obj in model.Objects ?? new List<TouristObject>())
        {
            if (obj == null || byId.ContainsKey(obj.Id))
                continue;

            objects.Add(obj);
            byId[obj.Id] = obj;
        }

        var routes = new List<TouristRoute>();
        foreach (var record in model.Routes ?? new List<RouteRecord>())
        {
            if (record == null || string.IsNullOrWhiteSpace(record.Name))
                continue;

            var pointIds = record.PointIds ?? new List<Guid>();
            var distances = record.Distances ?? new List<double>();

            if (pointIds.Count < 2 || distances.Count != pointIds.Count - 1)
                continue;

            var points = new List<TouristObject>();
            bool allFound = true;
            foreach (Guid id in pointIds)
            {
                if (!byId.TryGetValue(id, out TouristObject? point))
                {
                    allFound = false;
                    break;
                }

                points.Add(point);
            }

            if (!allFound)
                continue;

            try
            {
                var route = new TouristRoute(record.Name, record.Mode) { Id = record.Id };
                route.AddPoint(points[0]);
                for (int i = 1; i < points.Count; i++)
                    route.AddPoint(points[i], distances[i - 1]);

                routes.Add(route);
            }
            catch (ArgumentException)
            {
                // Повреждённая запись маршрута пропускается, остальные данные загружаются.
            }
        }

        return new AppData { Objects = objects, Routes = routes };
    }
}

internal sealed class StorageModel
{
    public List<TouristObject> Objects { get; set; } = new();
    public List<RouteRecord> Routes { get; set; } = new();
}

internal sealed class RouteRecord
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public TravelMode Mode { get; set; }
    public List<Guid> PointIds { get; set; } = new();
    public List<double> Distances { get; set; } = new();
}
