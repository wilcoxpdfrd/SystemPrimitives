using System;
namespace System.Text
{
    public struct ExtendedChars
    {
        /// <summary>
        /// Right double angle quotes = '»' (byte 187)
        /// </summary>
        public const byte RAQUO = 0b10111011;
        /// <summary>
        /// Fraction 3/4 = '3⁄4' (byte 190)
        /// </summary>
        public const byte FRAC34 = 0b10111110;
        /// <summary>
        /// Inverted question mark = '¿' (byte 191)
        /// </summary>
        public const byte IQUEST = 0b10111111;
        /// <summary>
        /// Latin small letter i with diaeresis = 'ï' (byte 239)
        /// </summary>
        public const byte IUML = 0b11101111;
        /// <summary>
        /// Latin small letter thorn = 'þ' (byte 254)
        /// </summary>
        public const byte THORN = 0b11111110;
        /// <summary>
        /// Latin small letter y with diaeresis = 'ÿ (byte 255)
        /// </summary>
        public const byte YUML = 0b11111111;
    }
}
