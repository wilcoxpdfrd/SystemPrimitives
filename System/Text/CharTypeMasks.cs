using System;
using System.Collections.Generic;
using System.Text;

namespace System.Text
{
    /// <summary>
    /// Used as a mask with a single character byte to test whether the 
    /// character is one of the <see cref="CharTypes"/>.
    /// </summary>
    public struct CharTypeMasks
    {
        public const int AlphaChar = 1; //(0b00000001) 3,91
        public const int AlphaNumericChar = 2; //(0b00000010) //3,90,91
        public const int WhiteSpaceChar = 4; // (0b00000100) 68,108,124
        public const int TextChar = 8; // (0b00001000) 72,88,90,91,108,124 
        public const int AttributeTextChar = 16; // (0b00010000) 88,90,91,124
        public const int InlineWhtespaceChar = 32; // (0b00100000) 108,124
        public const int MultilineTextChar = 64; // (0b00100000) 68,72,88,90,91,108,124
    }
}
