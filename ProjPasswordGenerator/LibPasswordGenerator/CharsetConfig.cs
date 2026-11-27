using System;
using System.Collections.Generic;
using System.Text;

namespace LibPasswordGenerator
{
    public sealed record CharsetConfig
    {
        public const bool DefaultUseLower = true;
        public const bool DefaultUseUpper = true;
        public const bool DefaultUseDigits = true;
        public const bool DefaultUseSpecial = false;
        public const bool DefaultUseSimilar = true;

        public bool UseLower { get; init; } = DefaultUseLower;
        public bool UseUpper { get; init; } = DefaultUseUpper;
        public bool UseDigits { get; init; } = DefaultUseDigits;
        public bool UseSpecial { get; init; } = DefaultUseSpecial;
        public bool UseSimilar { get; init; } = DefaultUseSimilar;

        public static CharsetConfig Default { get; } = new();

        public static CharsetConfig LettersOnly { get; } =
            Default with { UseLower = true, UseUpper = true, UseDigits = false, UseSpecial = false };

        public static CharsetConfig DigitsOnly { get; } =
            Default with { UseLower = false, UseUpper = false, UseDigits = true, UseSpecial = false };
    }

}

