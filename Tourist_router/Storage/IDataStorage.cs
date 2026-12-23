namespace TouristRouteManager.Storage;

/// <summary>
/// Абстракция хранилища данных. Позволяет заменить JSON на XML, SQLite и т. п.
/// без изменения сервисов и интерфейса.
/// </summary>
public interface IDataStorage
{
    AppData Load();
    void Save(AppData data);
}
