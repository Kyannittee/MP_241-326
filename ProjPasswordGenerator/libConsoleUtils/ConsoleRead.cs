namespace libConsoleUtils
{
    public class ConsoleRead
    {
        public static string preffixRead = "  ";
        public static int ReadInt(string message, int defaultValue, int minValue = 0, int maxValue = 250)
        {
            if (minValue > maxValue) throw new ArgumentOutOfRangeException(nameof(minValue));
            if (defaultValue < minValue) throw new ArgumentOutOfRangeException(nameof(defaultValue));
            if (defaultValue > maxValue) throw new ArgumentOutOfRangeException(nameof(defaultValue));

            while (true)

            {
                Console.WriteLine($"{preffixRead}{message} (от {minValue} до {maxValue}): ");
                var input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                    return defaultValue;

                if (int.TryParse(input, out var value) && value >= minValue && value <= maxValue)
                    return value;

                Console.WriteLine($"Ошибка: Введите целое число от {minValue} до {maxValue} или нажмите Enter\n");
            }
        }

        public static bool ReadYesNo(string message, bool defaultValue)
        {
            while (true)
            {
                string hint = defaultValue ? "Y/n" : "y/N";
                Console.Write($"{preffixRead}{message} [{hint}]: ");
                var input = Console.ReadLine()?.Trim().ToUpperInvariant();

                if (string.IsNullOrEmpty(input))
                    return defaultValue;

                if (input == "Y") return true;
                if (input == "N") return false;

                Console.WriteLine("Ошибка: Введите Y, N или надмите Enter\n");
            }
        }
    }
}

