using System.Globalization;

namespace SecurityApp.UI;

/// <summary>
/// Ввод с клавиатуры с проверкой: каждый метод спрашивает заново, пока не введут правильное значение.
/// </summary>
public static class ConsoleInput
{
    private const string DateFormat = "dd.MM.yyyy";
    private const string DateTimeFormat = "dd.MM.yyyy HH:mm";

    /// <summary>Строка, которая может быть пустой.</summary>
    public static string ReadOptionalString(string prompt)
    {
        Console.Write(prompt);
        string? line = Console.ReadLine();
        if (line == null)
        {
            // Ввод закончился (например, нажали Ctrl+Z): дальше читать нечего
            Console.WriteLine();
            Environment.Exit(0);
        }
        return line.Trim();
    }

    /// <summary>Непустая строка.</summary>
    public static string ReadString(string prompt)
    {
        while (true)
        {
            string text = ReadOptionalString(prompt);
            if (text.Length > 0) return text;
            Console.WriteLine("  Значение не может быть пустым.");
        }
    }

    /// <summary>Целое число от min до max.</summary>
    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            string text = ReadOptionalString(prompt);
            if (int.TryParse(text, out int value) && value >= min && value <= max) return value;
            Console.WriteLine($"  Введите целое число от {min} до {max}.");
        }
    }

    /// <summary>Денежная сумма. Можно писать и через точку, и через запятую.</summary>
    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            string text = ReadOptionalString(prompt).Replace(',', '.');
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value)) return value;
            Console.WriteLine("  Введите число, например 1500 или 99.50");
        }
    }

    /// <summary>Дата в формате дд.мм.гггг.</summary>
    public static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            string text = ReadOptionalString(prompt);
            if (DateTime.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                return date;
            }
            Console.WriteLine("  Введите дату в формате дд.мм.гггг, например 15.03.2026");
        }
    }

    /// <summary>Дата и время в формате дд.мм.гггг чч:мм. Пустой ввод означает "сейчас".</summary>
    public static DateTime ReadDateTimeOrNow(string prompt)
    {
        while (true)
        {
            string text = ReadOptionalString(prompt);
            if (text.Length == 0) return DateTime.Now;

            string[] formats = { DateTimeFormat, DateFormat };
            if (DateTime.TryParseExact(text, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                return date;
            }
            Console.WriteLine("  Введите дату и время в формате дд.мм.гггг чч:мм, например 15.03.2026 19:05");
        }
    }

    /// <summary>Ответ да/нет.</summary>
    public static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            string text = ReadOptionalString(prompt + " (д/н): ").ToLower();
            if (text == "д" || text == "да" || text == "y") return true;
            if (text == "н" || text == "нет" || text == "n") return false;
            Console.WriteLine("  Ответьте д или н.");
        }
    }

    /// <summary>
    /// Выбор значения перечисления из пронумерованного списка.
    /// toText переводит значение в русский текст для показа.
    /// </summary>
    public static T ReadEnum<T>(string title, Func<T, string> toText) where T : struct, Enum
    {
        T[] values = Enum.GetValues<T>();
        Console.WriteLine(title);
        for (int i = 0; i < values.Length; i++)
        {
            Console.WriteLine($"  {i + 1}. {toText(values[i])}");
        }
        int number = ReadInt("Ваш выбор: ", 1, values.Length);
        return values[number - 1];
    }
}
