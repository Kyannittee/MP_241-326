using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace LibPasswordGenerator
{
    public class PasswordGenerator
    {
        public const int DefaultLength = 20;
        public const int MinLength = 4;
        public const int MaxLength = 120;

        public const int DefaultCount = 5;
        public const int MinCount = 1;
        public const int MaxCount = 100;

        private static string GeneratorCoreV1(int length, string chars)
        {
            // (1)
            //var result = new char[length];
            //for (int i = 0; i < length; i++)
            //    result[i] = chars[RandomNumberGenerator.GetInt32(chars.Length)];
            //return new string(result);

            // (2)
            return RandomNumberGenerator.GetString(chars, length);
        }

        public static string Generator(int length, string chars)
        {
            ValidateParamLength(length);
            ValidateParamChars(chars);

            return GeneratorCoreV1(length, chars);
        }

        public static string Generator(int length, CharsetConfig? charsetConfig = null) =>
            Generator(length, PasswordCharset.Build(charsetConfig));

        public static string[] GeneratorMany(int count, int length, string chars)
        {
            ValidateParamCount(count);
            ValidateParamLength(length);
            ValidateParamChars(chars);

            var result = new string[count];
            for (int i = 0; i < count; i++)
                result[i] = GeneratorCoreV1(length, chars);
            return result;
        }

        private static void ValidateParamCount(int count)
        {
            if (count < MinCount || count > MaxCount)
                throw new ArgumentOutOfRangeException(
                    nameof(count), $"Количество паролей должно быть от {MinCount} до {MaxCount}.");
        }

        private static void ValidateParamChars(string chars)
        {
            if (string.IsNullOrEmpty(chars))
                throw new ArgumentException("Набор символов пуст.", nameof(chars));
        }

        private static void ValidateParamLength(int length)
        {
            if (length < MinLength || length > MaxLength)
                throw new ArgumentOutOfRangeException(
                    nameof(length), $"Длина должна быть от {MinLength} до {MaxLength}.");
        }

        public static string[] GeneratorMany(int count, int length, CharsetConfig? charsetConfig = null) =>
            GeneratorMany(count, length, PasswordCharset.Build(charsetConfig));
    }
}

