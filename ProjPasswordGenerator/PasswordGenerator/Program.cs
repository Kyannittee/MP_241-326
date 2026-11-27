using LibPasswordGenerator;
using libConsoleUtils;
using System.ComponentModel;

namespace cnsPasswordGenerator
{
    internal class Program
    {
        private static int _length = PasswordGenerator.DefaultLength;
        private static CharsetConfig _charsetConfig = CharsetConfig.Default;
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("--- Генератор паролей ---");
                //Console.WriteLine(_charsetConfig);
                Console.WriteLine($"Длина: {_length}, Символы: {GetCharsetDescription(_charsetConfig)}");
                Console.WriteLine("1 - Сгенерировать один пароль");
                Console.WriteLine("2 - Сгенерировать несколько паролей");
                Console.WriteLine("3 - Настройки параметров генераторов паролей");
                Console.WriteLine("0 - Выход");

                Console.Write("Выберите пункт: ");
                var input = Console.ReadLine()?.Trim();

                switch (input)
                {
                    case "1": MenuPasswordGeneratorOne(); break;
                    case "2": MenuPasswordGeneratorMany(); break;
                    case "3": MenuPasswordGeneratorConfig(); break;
                    case "0":
                    case "":
                    case null:
                        Console.WriteLine("Пока!");
                        return;
                    default:
                        Console.WriteLine("Ошибка: введите 1, 2, 3, 0 или нажмине Enter\n");
                        break;
                }
            }
        }

        private static string GetCharsetDescription(CharsetConfig charsetConfig)
        {
            var group = new List<string>();
            if (charsetConfig.UseLower) group.Add("a-z");
            if (charsetConfig.UseUpper) group.Add("A-Z");
            if (charsetConfig.UseDigits) group.Add("0-9");
            if (charsetConfig.UseSpecial) group.Add("#$%");

            return string.Join(", ", group);
        }
        private static void MenuPasswordGeneratorConfig()
        {
            Console.WriteLine("Настройки");
            Console.WriteLine("Нажмите Enter, чтобы оставить текущее значение");
            _length = ConsoleRead.ReadInt("Длина пароля",
                defaultValue: _length, // тут менять
                minValue: PasswordGenerator.MinLength,  
                maxValue: PasswordGenerator.MaxLength); 
            Console.WriteLine("Наборы символов: ");
            _charsetConfig = _charsetConfig with
            {
                UseLower = ConsoleRead.ReadYesNo("Использовать строчные буквы", defaultValue: _charsetConfig.UseLower),
                UseUpper = ConsoleRead.ReadYesNo("Использовать заглавные буквы", defaultValue: _charsetConfig.UseUpper),
                UseDigits = ConsoleRead.ReadYesNo("Использовать цифры", defaultValue: _charsetConfig.UseDigits),
                UseSpecial = ConsoleRead.ReadYesNo("Использовать специальные символы", defaultValue: _charsetConfig.UseSpecial),
                UseSimilar = ConsoleRead.ReadYesNo("Использоать похожие символы", defaultValue: _charsetConfig.UseSimilar)
            };
            Console.WriteLine("Настройки сохранены\n");
        }
        private static void MenuPasswordGeneratorOne()
        {
            Console.WriteLine("Результат:");
            var password = PasswordGenerator.Generator(_length, _charsetConfig);
            Console.WriteLine(password);
            Console.WriteLine();
        }

        private static void MenuPasswordGeneratorMany()
        {
            int count = ConsoleRead.ReadInt("Количество паролей",
                defaultValue: PasswordGenerator.DefaultCount,
                minValue: PasswordGenerator.MinCount,
                maxValue: PasswordGenerator.MaxCount);
            Console.WriteLine("Результат:");
            var passwords = PasswordGenerator.GeneratorMany(count, _length, _charsetConfig);
            Console.WriteLine(string.Join(Environment.NewLine, passwords));
            Console.WriteLine();
        }
    }
}
