using System.Globalization;
using AssetTrackingSystem.Exceptions;
using AssetTrackingSystem.Models;

namespace AssetTrackingSystem.UI;

// Reads and validates user input; error messages are printed with ConsoleMessages
public static class InputHelper
{
    // The one date format of the app: used for input, prompts and the table
    public const string DateFormat = "yyyy-MM-dd";

    // Ask until the user enters non-empty text
    public static string ReadText(string prompt, string emptyInputMessage)
    {
        while (true)
        {
            Console.Write(prompt);
            string? userInput = Console.ReadLine();

            // ReadLine() returns null when the input stream is closed (Ctrl+Z or redirected input has ended).
            if (userInput == null)
            {
                throw new InputClosedException();
            }

            if (!string.IsNullOrWhiteSpace(userInput))
            {
                return userInput.Trim();
            }

            ConsoleMessages.ShowError(emptyInputMessage);
        }
    }

    // Like ReadText, but "q" cancels the current operation
    public static string ReadTextOrCancel(string prompt, string emptyInputMessage)
    {
        string userInput = ReadText(prompt, emptyInputMessage);
        if (userInput.Equals("q", StringComparison.OrdinalIgnoreCase))
        {
            throw new UserCancelledException();
        }
        return userInput;
    }

    // Ask until the price is valid (rules live in Asset.IsValidPrice)
    public static decimal ReadPrice(string prompt, string emptyInputMessage, string invalidPriceMessage)
    {
        while (true)
        {
            string userInput = ReadTextOrCancel(prompt, emptyInputMessage);
            if (TryParsePrice(userInput, out decimal price) && Asset.IsValidPrice(price))
            {
                return price;
            }
            ConsoleMessages.ShowError(invalidPriceMessage);
        }
    }

    // Read a price with a dot or a comma as the decimal separator, on any computer:
    // "12.50" and "12,50" both give 12.50. Thousands separators are not allowed, so "1,234.50" fails.
    // Separate from ReadPrice, so it can be tested without the console.
    public static bool TryParsePrice(string input, out decimal price)
    {
        string normalized = input.Replace(',', '.');
        return decimal.TryParse(normalized, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out price);
    }

    // Ask until the date has the format DateFormat and is not in the future (Asset.IsValidDate)
    //https://learn.microsoft.com/en-us/dotnet/api/system.datetime.tryparseexact?view=net-10.0#system-datetime-tryparseexact(system-string-system-string-system-iformatprovider-system-globalization-datetimestyles-system-datetime@)
    public static DateTime ReadDate(string prompt, string emptyInputMessage, string invalidDateMessage)
    {
        while (true)
        {
            string userInput = ReadTextOrCancel(prompt, emptyInputMessage);
            if (DateTime.TryParseExact(userInput, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)
                && Asset.IsValidDate(date))
            {
                return date;
            }
            ConsoleMessages.ShowError(invalidDateMessage);
        }
    }

    // Ask until the user enters a whole number between min and max (type and office choice)
    public static int ReadNumberInRange(string prompt, int min, int max, string emptyInputMessage, string invalidNumberMessage)
    {
        while (true)
        {
            string userInput = ReadTextOrCancel(prompt, emptyInputMessage);
            if (int.TryParse(userInput, out int number) && number >= min && number <= max)
            {
                return number;
            }
            ConsoleMessages.ShowError(invalidNumberMessage);
        }
    }

    // Ask until the id is a whole number greater than 0
    public static int ReadId(string prompt, string emptyInputMessage, string invalidIdMessage)
    {
        while (true)
        {
            string userInput = ReadTextOrCancel(prompt, emptyInputMessage);
            if (int.TryParse(userInput, out int id) && id > 0)
            {
                return id;
            }
            ConsoleMessages.ShowError(invalidIdMessage);
        }
    }

    // Ask until the answer is y/yes (true) or n/no (false)
    public static bool ReadYesNo(string prompt, string emptyInputMessage, string invalidAnswerMessage)
    {
        while (true)
        {
            string answer = ReadText(prompt, emptyInputMessage).ToLower();
            if (answer == "y" || answer == "yes")
            {
                return true;
            }
            if (answer == "n" || answer == "no")
            {
                return false;
            }
            ConsoleMessages.ShowError(invalidAnswerMessage);
        }
    }
}
