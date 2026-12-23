namespace TouristRouteManager.Storage;

/// <summary>
/// Ошибка чтения или записи данных приложения.
/// </summary>
public class DataStorageException : Exception
{
    public DataStorageException(string message) : base(message) { }

    public DataStorageException(string message, Exception innerException)
        : base(message, innerException) { }
}
