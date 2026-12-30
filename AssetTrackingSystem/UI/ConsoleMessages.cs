namespace AssetTrackingSystem.UI;

// Prints colored messages and headers: red = error, green = success, magenta = info, yellow = warning
public static class ConsoleMessages
{
    public static void ShowError(string message) => WriteInColor(message, ConsoleColor.Red);

    public static void ShowSuccess(string message) => WriteInColor(message, ConsoleColor.Green);

    public static void ShowInfo(string message) => WriteInColor(message, ConsoleColor.Magenta);

    public static void ShowWarning(string message) => WriteInColor(message, ConsoleColor.Yellow);

    // Text between two lines of the same length
    public static void ShowHeader(string text)
    {
        ShowInfo(new string('-', text.Length));
        ShowInfo(text);
        ShowInfo(new string('-', text.Length));
    }

    private static void WriteInColor(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}
