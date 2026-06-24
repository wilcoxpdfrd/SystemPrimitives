using System;

namespace System.Text
{
    public struct EncodingChars
    {
        /// <summary>
        /// UTF-8 BOM initial position (byte 239)
        /// </summary>
        public const byte UTF8_BOM_1 = 0b11101111;
        /// <summary>
        /// UTF-8 BOM second position (byte 187)
        /// </summary>
        public const byte UTF8_BOM_2 = 0b10111011;
        /// <summary>
        /// UTF-8 BOM final position (byte 191)
        /// </summary>
        public const byte UTF8_BOM_3 = 0b10111111;
        /// <summary>
        /// OxFE (byte 254)
        /// </summary>
        public const byte FE = 0b11111110;
        /// <summary>
        /// 0xFF (byte 255)
        /// </summary>
        public const byte FF = 0b11111111;
    }
}
