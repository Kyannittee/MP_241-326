using System;
using System.Collections.Generic;
using System.Text;

namespace LibPasswordGenerator
{
    // формирует набор символов по настройкам
    public static class PasswordCharset
    {
        public const string CharLower = "abcdefghijklmnopqrstuvwxyz";
        public const string CharUpper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        public const string CharDigits = "0123456789";
        public const string CharSpecial = "#$%[]<>.,";
        public const string CharSimilar = "0Oo1Ii|2Zz";

        public static string Build(CharsetConfig? charsetConfig = null)
        {
            charsetConfig ??= CharsetConfig.Default;

            string chars = string.Concat(
                charsetConfig.UseLower ? CharLower : "",
                charsetConfig.UseUpper ? CharUpper : "",
                charsetConfig.UseDigits ? CharDigits : "",
                charsetConfig.UseSpecial ? CharSpecial : "");

            if (charsetConfig.UseSimilar)
                return chars;

            var result = new StringBuilder(chars.Length);
            foreach (char c in chars)
                if (CharSimilar.IndexOf(c) < 0)
                    result.Append(c);
            return result.ToString();
        }

        public static string BuildCharset(bool useLower, bool useUpper, bool useDigits, bool useSpecial, bool useSimilar)
        {
            var config = new CharsetConfig
            {
                UseLower = useLower,
                UseUpper = useUpper,
                UseDigits = useDigits,
                UseSpecial = useSpecial,
                UseSimilar = useSimilar
            };

            return Build(config);
            //return string.Concat(useLower ? CharLower : "", useUpper ? CharUpper : "",
            //    useDigits ? CharDigits : "", useSpecial ? CharSpecial : "", useSimilar ? CharSimilar : "");
            // или
            // return (useLower ? CharLower : "") + (useUpper ? CharUpper : "") +
            // (useDigits ? CharDigits : "") + (useSpecial ? CharSpecial : "")
        }
    }
}

