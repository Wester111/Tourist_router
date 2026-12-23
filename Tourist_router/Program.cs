using System.Text;
using TouristRouteManager.Services;
using TouristRouteManager.Storage;
using TouristRouteManager.UI;

Console.OutputEncoding = Encoding.UTF8;

string dataPath = args.Length > 0
    ? args[0]
    : Path.Combine(Directory.GetCurrentDirectory(), "data.json");

var objectService = new ObjectService();
var routeService = new RouteService();
var storage = new JsonDataStorage(dataPath);
var menu = new MainMenu(objectService, routeService, storage);

try
{
    menu.Run();
}
catch (EndOfStreamException)
{
    Console.WriteLine();
}
