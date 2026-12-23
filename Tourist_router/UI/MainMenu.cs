using TouristRouteManager.Models;
using TouristRouteManager.Services;
using TouristRouteManager.Storage;

namespace TouristRouteManager.UI;

/// <summary>
/// Консольный интерфейс приложения: меню, ввод данных и вывод результатов.
/// </summary>
public class MainMenu
{
    private const int MaxNameLength = 30;

    private readonly ObjectService _objectService;
    private readonly RouteService _routeService;
    private readonly IDataStorage _storage;

    public MainMenu(ObjectService objectService, RouteService routeService, IDataStorage storage)
    {
        _objectService = objectService ?? throw new ArgumentNullException(nameof(objectService));
        _routeService = routeService ?? throw new ArgumentNullException(nameof(routeService));
        _storage = storage ?? throw new ArgumentNullException(nameof(storage));
    }

    public void Run()
    {
        LoadData(showMessage: false);

        while (true)
        {
            ConsoleHelper.ClearScreen();
            ConsoleHelper.PrintHeader("СИСТЕМА УПРАВЛЕНИЯ ТУРИСТИЧЕСКИМИ МАРШРУТАМИ");
            Console.WriteLine("1. Туристические точки (вершины, ключи, видовые, места отдыха, старты)");
            Console.WriteLine("2. Маршруты");
            Console.WriteLine("3. Поиск маршрутов");
            Console.WriteLine("4. Сортировка маршрутов");
            Console.WriteLine("5. Сохранить данные");
            Console.WriteLine("6. Загрузить данные");
            Console.WriteLine("0. Выход");
            Console.WriteLine();

            int choice = ConsoleHelper.ReadInt("Выберите пункт меню: ", 0, 6);
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    ObjectsMenu();
                    break;
                case 2:
                    RoutesMenu();
                    break;
                case 3:
                    SearchRoutes();
                    break;
                case 4:
                    SortRoutes();
                    break;
                case 5:
                    SaveData();
                    ConsoleHelper.Pause();
                    break;
                case 6:
                    LoadData(showMessage: true);
                    ConsoleHelper.Pause();
                    break;
                case 0:
                    SaveData();
                    Console.WriteLine("До встречи на тропе!");
                    return;
            }
        }
    }

    // ---------- Меню туристических точек ----------

    private void ObjectsMenu()
    {
        while (true)
        {
            ConsoleHelper.ClearScreen();
            ConsoleHelper.PrintHeader("ТУРИСТИЧЕСКИЕ ТОЧКИ");
            PrintObjects(_objectService.GetAll());
            Console.WriteLine();
            Console.WriteLine("1. Добавить точку");
            Console.WriteLine("2. Удалить точку");
            Console.WriteLine("0. Назад");
            Console.WriteLine();

            int choice = ConsoleHelper.ReadInt("Выберите действие: ", 0, 2);
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    AddObject();
                    break;
                case 2:
                    DeleteObject();
                    break;
                case 0:
                    return;
            }
        }
    }

    private void AddObject()
    {
        ConsoleHelper.PrintHeader("ДОБАВЛЕНИЕ ТОЧКИ");
        Console.WriteLine("Тип точки:");
        Console.WriteLine("  1. Вершина");
        Console.WriteLine("  2. Ключ / родник");
        Console.WriteLine("  3. Видовая точка");
        Console.WriteLine("  4. Место отдыха");
        Console.WriteLine("  5. Стартовая точка (начало маршрута)");
        int type = ConsoleHelper.ReadInt("Выберите тип: ", 1, 5);

        string name = ConsoleHelper.ReadNonEmptyString("Название: ");
        string area = ConsoleHelper.ReadNonEmptyString("Район / хребет / урочище: ");
        string description = ConsoleHelper.ReadOptionalString("Описание (необязательно): ");

        try
        {
            TouristObject touristObject = type switch
            {
                1 => CreatePeak(name, area, description),
                2 => CreateSpring(name, area, description),
                3 => CreateViewpoint(name, area, description),
                4 => CreateRestArea(name, area, description),
                _ => CreateTrailhead(name, area, description)
            };

            _objectService.Add(touristObject);
            SaveData();
            Console.WriteLine();
            ConsoleHelper.PrintSuccess($"Точка добавлена: {touristObject.GetInfo()}");
        }
        catch (ArgumentException ex)
        {
            ConsoleHelper.PrintError($"Ошибка: {ex.Message}");
        }

        ConsoleHelper.Pause();
    }

    private static Peak CreatePeak(string name, string area, string description)
    {
        int elevation = ConsoleHelper.ReadInt("Высота над уровнем моря, м: ", 1, 10000);
        return new Peak(name, area, description, elevation);
    }

    private static Spring CreateSpring(string name, string area, string description)
    {
        bool drinkable = ConsoleHelper.ReadYesNo("Вода питьевая?");
        return new Spring(name, area, description, drinkable);
    }

    private static Viewpoint CreateViewpoint(string name, string area, string description)
    {
        string direction = ConsoleHelper.ReadNonEmptyString("Что видно с точки: ");
        return new Viewpoint(name, area, description, direction);
    }

    private static RestArea CreateRestArea(string name, string area, string description)
    {
        bool campfire = ConsoleHelper.ReadYesNo("Есть кострище / мангал?");
        return new RestArea(name, area, description, campfire);
    }

    private static Trailhead CreateTrailhead(string name, string area, string description)
    {
        bool parking = ConsoleHelper.ReadYesNo("Есть парковка рядом?");
        string transport = ConsoleHelper.ReadOptionalString("Как добраться / транспорт (необязательно): ");
        return new Trailhead(name, area, description, parking, transport);
    }

    private void DeleteObject()
    {
        var objects = _objectService.GetAll();
        if (objects.Count == 0)
        {
            ConsoleHelper.PrintInfo("Справочник точек пуст.");
            ConsoleHelper.Pause();
            return;
        }

        var selected = ChooseObject("Выберите точку для удаления (0 — отмена): ", objects, allowCancel: true);
        if (selected == null)
            return;

        if (_routeService.IsObjectUsed(selected.Id))
        {
            ConsoleHelper.PrintError("Точка используется в одном или нескольких маршрутах. Сначала удалите эти маршруты.");
            ConsoleHelper.Pause();
            return;
        }

        if (ConsoleHelper.ReadYesNo($"Удалить точку «{selected.Name}»?"))
        {
            _objectService.Remove(selected.Id);
            SaveData();
            ConsoleHelper.PrintSuccess("Точка удалена.");
        }

        ConsoleHelper.Pause();
    }

    // ---------- Меню маршрутов ----------

    private void RoutesMenu()
    {
        while (true)
        {
            ConsoleHelper.ClearScreen();
            ConsoleHelper.PrintHeader("МАРШРУТЫ");
            PrintRoutes(_routeService.GetAll());
            Console.WriteLine();
            Console.WriteLine("1. Создать маршрут");
            Console.WriteLine("2. Подробности маршрута");
            Console.WriteLine("3. Удалить маршрут");
            Console.WriteLine("0. Назад");
            Console.WriteLine();

            int choice = ConsoleHelper.ReadInt("Выберите действие: ", 0, 3);
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    CreateRoute();
                    break;
                case 2:
                    ShowRouteDetails();
                    break;
                case 3:
                    DeleteRoute();
                    break;
                case 0:
                    return;
            }
        }
    }

    private void CreateRoute()
    {
        var objects = _objectService.GetAll();
        if (objects.Count < 2)
        {
            ConsoleHelper.PrintError("Для создания маршрута нужно минимум две туристические точки. Добавьте их в разделе «Туристические точки».");
            ConsoleHelper.Pause();
            return;
        }

        ConsoleHelper.PrintHeader("СОЗДАНИЕ МАРШРУТА");
        string name = ConsoleHelper.ReadNonEmptyString("Название маршрута: ");
        int modeChoice = ConsoleHelper.ReadInt("Способ передвижения (1 — пешком, 2 — велосипед): ", 1, 2);
        TravelMode mode = modeChoice == 1 ? TravelMode.Walking : TravelMode.Bicycle;

        Console.WriteLine();
        var start = ChooseObject("Выберите стартовую точку (0 — отмена): ", objects, allowCancel: true);
        if (start == null)
            return;

        TouristRoute route;
        try
        {
            route = _routeService.CreateRoute(name, mode, start);
        }
        catch (ArgumentException ex)
        {
            ConsoleHelper.PrintError($"Ошибка: {ex.Message}");
            ConsoleHelper.Pause();
            return;
        }

        while (true)
        {
            Console.WriteLine();
            ConsoleHelper.PrintHeader("ФОРМИРОВАНИЕ МАРШРУТА");
            PrintRoutePoints(route);
            Console.WriteLine();

            var usedIds = route.GetAllPoints().Select(p => p.Id).ToHashSet();
            var available = objects.Where(p => !usedIds.Contains(p.Id)).ToList();
            if (available.Count == 0)
            {
                ConsoleHelper.PrintInfo("Все доступные точки уже добавлены в маршрут.");
                break;
            }

            var next = ChooseObject("Выберите следующую точку (0 — завершить маршрут): ", available, allowCancel: true);
            if (next == null)
                break;

            var lastPoint = route.GetAllPoints()[^1];
            double distance = ConsoleHelper.ReadPositiveDouble(
                $"Расстояние от «{lastPoint.Name}» до «{next.Name}», км: ");

            try
            {
                route.AddPoint(next, distance);
            }
            catch (ArgumentException ex)
            {
                ConsoleHelper.PrintError($"Ошибка: {ex.Message}");
                ConsoleHelper.Pause();
            }
        }

        if (route.GetAllPoints().Count < 2)
        {
            _routeService.RemoveRoute(route.Id);
            ConsoleHelper.PrintInfo("Маршрут не сохранён: в нём должна быть хотя бы одна пара точек.");
            ConsoleHelper.Pause();
            return;
        }

        SaveData();
        Console.WriteLine();
        ConsoleHelper.PrintSuccess(
            $"Маршрут «{route.Name}» создан: {route.GetTotalDistanceKm():F2} км, " +
            $"точек: {route.GetAllPoints().Count}, время: ~{FormatTime(route.GetEstimatedTotalTime())}.");
        ConsoleHelper.Pause();
    }

    private void ShowRouteDetails()
    {
        var routes = _routeService.GetAll();
        if (routes.Count == 0)
        {
            ConsoleHelper.PrintInfo("Маршруты ещё не созданы.");
            ConsoleHelper.Pause();
            return;
        }

        var route = ChooseRoute("Выберите маршрут (0 — отмена): ", routes);
        if (route == null)
            return;

        ConsoleHelper.PrintHeader($"МАРШРУТ: {route.Name}");
        Console.WriteLine($"Способ передвижения: {ModeName(route.Mode)}");
        Console.WriteLine($"Точек: {route.GetAllPoints().Count}");
        Console.WriteLine($"Протяжённость: {route.GetTotalDistanceKm():F2} км");
        Console.WriteLine($"Время в пути: ~{FormatTime(route.GetTravelTime())}");
        Console.WriteLine($"Время на привалы: ~{FormatTime(route.GetStopTime())}");
        Console.WriteLine($"Общее время: ~{FormatTime(route.GetEstimatedTotalTime())}");
        Console.WriteLine();

        Console.WriteLine("Точки маршрута:");
        PrintRoutePoints(route);

        if (route.Segments.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine("Участки:");
            for (int i = 0; i < route.Segments.Count; i++)
            {
                var segment = route.Segments[i];
                Console.WriteLine($"  {i + 1}. {segment.From.Name} -> {segment.To.Name}: {segment.DistanceKm:F2} км");
            }
        }

        ConsoleHelper.Pause();
    }

    private void DeleteRoute()
    {
        var routes = _routeService.GetAll();
        if (routes.Count == 0)
        {
            ConsoleHelper.PrintInfo("Маршруты ещё не созданы.");
            ConsoleHelper.Pause();
            return;
        }

        var route = ChooseRoute("Выберите маршрут для удаления (0 — отмена): ", routes);
        if (route == null)
            return;

        if (ConsoleHelper.ReadYesNo($"Удалить маршрут «{route.Name}»?"))
        {
            _routeService.RemoveRoute(route.Id);
            SaveData();
            ConsoleHelper.PrintSuccess("Маршрут удалён.");
        }

        ConsoleHelper.Pause();
    }

    // ---------- Поиск и сортировка ----------

    private void SearchRoutes()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.PrintHeader("ПОИСК МАРШРУТОВ");

        string name = ConsoleHelper.ReadOptionalString("Часть названия маршрута (Enter — не учитывать): ");

        Guid? startId = null;
        Guid? endId = null;
        Guid? containsId = null;

        var objects = _objectService.GetAll();
        if (objects.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine("Точки (0 — не использовать фильтр):");
            PrintObjects(objects);
            Console.WriteLine();

            int startChoice = ConsoleHelper.ReadInt("Стартовая точка: ", 0, objects.Count);
            int endChoice = ConsoleHelper.ReadInt("Конечная точка: ", 0, objects.Count);
            int containsChoice = ConsoleHelper.ReadInt("Точка входит в маршрут: ", 0, objects.Count);

            if (startChoice > 0) startId = objects[startChoice - 1].Id;
            if (endChoice > 0) endId = objects[endChoice - 1].Id;
            if (containsChoice > 0) containsId = objects[containsChoice - 1].Id;
        }

        Console.WriteLine();
        var found = _routeService.Search(name, startId, endId, containsId);
        PrintRoutes(found);
        ConsoleHelper.Pause();
    }

    private void SortRoutes()
    {
        ConsoleHelper.ClearScreen();
        ConsoleHelper.PrintHeader("СОРТИРОВКА МАРШРУТОВ");

        if (_routeService.GetAll().Count == 0)
        {
            ConsoleHelper.PrintInfo("Маршруты ещё не созданы.");
            ConsoleHelper.Pause();
            return;
        }

        Console.WriteLine("Сортировать по:");
        Console.WriteLine("  1. Названию");
        Console.WriteLine("  2. Протяжённости");
        Console.WriteLine("  3. Общему времени");
        Console.WriteLine("  4. Количеству точек");
        int fieldChoice = ConsoleHelper.ReadInt("Выберите поле: ", 1, 4);
        int direction = ConsoleHelper.ReadInt("Направление (1 — по возрастанию, 2 — по убыванию): ", 1, 2);

        Console.WriteLine();
        var sorted = _routeService.Sort(
            _routeService.GetAll(),
            (RouteSortField)fieldChoice,
            descending: direction == 2);
        PrintRoutes(sorted);
        ConsoleHelper.Pause();
    }

    // ---------- Сохранение и загрузка ----------

    private void SaveData()
    {
        try
        {
            _storage.Save(new AppData
            {
                Objects = _objectService.GetAll().ToList(),
                Routes = _routeService.GetAll().ToList()
            });
        }
        catch (DataStorageException ex)
        {
            ConsoleHelper.PrintError($"Не удалось сохранить данные: {ex.Message}");
        }
    }

    private void LoadData(bool showMessage)
    {
        try
        {
            AppData data = _storage.Load();
            _objectService.ReplaceAll(data.Objects);
            _routeService.ReplaceAll(data.Routes);

            if (showMessage)
                ConsoleHelper.PrintSuccess($"Данные загружены: точек — {data.Objects.Count}, маршрутов — {data.Routes.Count}.");
        }
        catch (DataStorageException ex)
        {
            _objectService.ReplaceAll(Array.Empty<TouristObject>());
            _routeService.ReplaceAll(Array.Empty<TouristRoute>());
            ConsoleHelper.PrintError($"Не удалось загрузить данные: {ex.Message}");
            ConsoleHelper.PrintInfo("Приложение продолжит работу с пустым набором данных.");
        }
    }

    // ---------- Вспомогательные методы вывода и выбора ----------

    private static TouristObject? ChooseObject(
        string prompt,
        IReadOnlyList<TouristObject> objects,
        bool allowCancel)
    {
        PrintObjects(objects);
        int min = allowCancel ? 0 : 1;
        int choice = ConsoleHelper.ReadInt(prompt, min, objects.Count);
        return choice == 0 ? null : objects[choice - 1];
    }

    private static TouristRoute? ChooseRoute(string prompt, IReadOnlyList<TouristRoute> routes)
    {
        PrintRoutes(routes);
        Console.WriteLine();
        int choice = ConsoleHelper.ReadInt(prompt, 0, routes.Count);
        return choice == 0 ? null : routes[choice - 1];
    }

    private static void PrintObjects(IReadOnlyList<TouristObject> objects)
    {
        if (objects.Count == 0)
        {
            Console.WriteLine("  (точек пока нет)");
            return;
        }

        for (int i = 0; i < objects.Count; i++)
            Console.WriteLine($"  {i + 1,3}. {objects[i].GetInfo()}");
    }

    private static void PrintRoutes(IEnumerable<TouristRoute> routes)
    {
        var list = routes.ToList();
        if (list.Count == 0)
        {
            Console.WriteLine("  (маршруты не найдены)");
            return;
        }

        Console.WriteLine($"{"№",-3} {"Название",-MaxNameLength} {"Режим",-10} {"Точек",5} {"Длина, км",10} {"Время",7}");
        Console.WriteLine(new string('-', 3 + 1 + MaxNameLength + 1 + 10 + 1 + 5 + 1 + 10 + 1 + 7));

        for (int i = 0; i < list.Count; i++)
        {
            var route = list[i];
            string name = Truncate(route.Name, MaxNameLength);
            Console.WriteLine(
                $"{i + 1,-3} {name,-MaxNameLength} {ModeName(route.Mode),-10} " +
                $"{route.GetAllPoints().Count,5} {route.GetTotalDistanceKm(),10:F2} " +
                $"{FormatTime(route.GetEstimatedTotalTime()),7}");
        }
    }

    private static void PrintRoutePoints(TouristRoute route)
    {
        var points = route.GetAllPoints();
        Console.WriteLine("  Старт и точки по порядку:");
        for (int i = 0; i < points.Count; i++)
            Console.WriteLine($"    {i + 1}. {points[i].GetInfo()}");
    }

    private static string ModeName(TravelMode mode)
    {
        return mode == TravelMode.Bicycle ? "Велосипед" : "Пешком";
    }

    private static string FormatTime(TimeSpan time)
    {
        int totalHours = (int)time.TotalHours;
        return $"{totalHours:00}:{time.Minutes:00}";
    }

    private static string Truncate(string value, int maxLength)
    {
        if (value.Length <= maxLength)
            return value;

        return value[..(maxLength - 1)] + "…";
    }
}
