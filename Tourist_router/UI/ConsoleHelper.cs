using System.Globalization;

namespace TouristRouteManager.UI;

/// <summary>
/// Вспомогательные методы безопасного ввода и оформления консольного вывода.
/// </summary>
public static class ConsoleHelper
{
    public static void ClearScreen()
    {
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            // Консоль может быть перенаправлена (например, при запуске из IDE или теста).
        }
    }

    public static void PrintHeader(string title)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(title);
        Console.WriteLine(new string('=', Math.Max(title.Length, 40)));
        Console.ResetColor();
    }

    public static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void PrintInfo(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Нажмите Enter, чтобы продолжить...");
        ReadLineOrThrow();
    }

    public static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = ReadLineOrThrow().Trim();
            if (input.Length > 0)
                return input;

            PrintError("Строка не может быть пустой. Попробуйте ещё раз.");
        }
    }

    public static string ReadOptionalString(string prompt)
    {
        Console.Write(prompt);
        return ReadLineOrThrow().Trim();
    }

    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = ReadLineOrThrow().Trim();

            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out int value) &&
                value >= min && value <= max)
            {
                return value;
            }

            PrintError($"Введите целое число от {min} до {max}.");
        }
    }

    public static double ReadPositiveDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = ReadLineOrThrow().Trim().Replace(',', '.');

            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) &&
                !double.IsNaN(value) && !double.IsInfinity(value) && value > 0)
            {
                return value;
            }

            PrintError("Введите положительное число (например, 2.5 или 2,5).");
        }
    }

    public static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (д/н): ");
            string input = ReadLineOrThrow().Trim().ToLowerInvariant();

            if (input is "д" or "да" or "y" or "yes")
                return true;

            if (input is "н" or "нет" or "n" or "no")
                return false;

            PrintError("Ответьте «д» или «н».");
        }
    }

    private static string ReadLineOrThrow()
    {
        return Console.ReadLine() ?? throw new EndOfStreamException();
    }
}
