using System;

namespace System.Text
{
    public struct PrintableChars
    {
        /// <summary>
        /// Space = ' ' (byte 32)
        /// </summary>
        public const byte SPACE = 0b00100000;
        /// <summary>
        /// Exclamation Point = '!' (byte 33) 
        /// </summary>
        public const byte EXCLAMATION_POINT = 0b00100001;
        /// <summary>
        /// Double quotes(or speech mark = '"' (byte 34)
        /// </summary>
        public const byte DOUBLE_QUOTE = 0b00100010;
        /// <summary>
        /// Number (or hash mark) = '#' (byte 35)
        /// </summary>
        public const byte NUMBER_SIGN = 0b00100011;
        /// <summary>
        /// Dollar Sign = '$' (byte 36);
        /// </summary>
        public const byte DECIMAL_SIGN = 0b00100100;
        /// <summary>
        /// Percent Sign = '%' (byte 37);
        /// </summary>
        public const byte PERCENT_SIGN = 0b00100101;
        /// <summary>
        /// Ampersand = '&amp;' (byte 38);
        /// </summary>
        public const byte AMPERSAND = 0b00100110;
        /// <summary>
        /// Single Quote = ''' (byte 39);
        /// </summary>
        public const byte SINGLE_QUOTE = 0b00100111;
        /// <summary>
        /// Open parenthesis (or open bracket) = '(' (byte 40);
        /// </summary>
        public const byte OPEN_PARENTHESIS = 0b00101000;
        /// <summary>
        /// Close parenthesis (or close bracket) = ')' (byte 41);
        /// </summary>
        public const byte CLOSE_PARENTHESIS = 0b00101001;
        /// <summary>
        /// Asterisk = '*' (byte 42);
        /// </summary>
        public const byte ASTERISK = 0b00101010;
        /// <summary>
        /// Plus Sign = '+' (byte 43);
        /// </summary>
        public const byte PLUS = 0b00101011;
        /// <summary>
        /// Comma = ',' (byte 44);
        /// </summary>
        public const byte COMMA = 0b00101100;
        /// <summary>
        /// Hyphen = '-' (byte 45);
        /// </summary>
        public const byte HYPHEN = 0b00101101;
        /// <summary>
        /// Period, dot or full stop = '.' (byte 46)
        /// </summary>
        public const byte PERIOD = 0b00101110;
        /// <summary>
        /// Slash or divide = '/' (byte 47)
        /// </summary>
        public const byte SLASH = 0b00101111;
        /// <summary>
        /// Zero = '0' (byte 48)
        /// </summary>
        public const byte ZERO = 0b00110000;
        /// <summary>
        /// One = '1' (byte 49)
        /// </summary>
        public const byte ONE = 0b00110001;
        /// <summary>
        /// Two = '2' (byte 50)
        /// </summary>
        public const byte TWO = 0b00110010;
        /// <summary>
        /// Three = '3' (byte 51)
        /// </summary>
        public const byte THREE = 0b00110011;
        /// <summary>
        /// Four = '4' (byte 52)
        /// </summary>
        public const byte FOUR = 0b00110100;
        /// <summary>
        /// Five = '5' (byte 53)
        /// </summary>
        public const byte FIVE = 0b00110101;
        /// <summary>
        /// Six = '6' (byte 54)
        /// </summary>
        public const byte SIX = 0b00110110;
        /// <summary>
        /// Seven = '7' (byte 55)
        /// </summary>
        public const byte SEVEN = 0b00110111;
        /// <summary>
        /// Eight = '8' (byte 56)
        /// </summary>
        public const byte EIGHT = 0b00111000;
        /// <summary>
        /// Nine = '9' (byte 57)
        /// </summary>
        public const byte NINE = 0b00111001;
        /// <summary>
        /// Colon = ':' (byte 58)
        /// </summary>
        public const byte COLON = 0b00111010;
        /// <summary>
        /// Semicolon = ';' (byte 59)
        /// </summary>
        public const byte SEMI_COLON = 0b00111011;
        /// <summary>
        /// Less Than = '&lt;' (byte 60)
        /// </summary>
        public const byte LESS_THAN = 0b00111100;
        /// <summary>
        /// Equals = '=' (byte 61)
        /// </summary>
        public const byte EQUALS = 0b00111101;
        /// <summary>
        /// Greater Than = '>' (byte 62)
        /// </summary>
        public const byte GREATER_THAN = 0b00111110;
        /// <summary>
        /// Question Mark = '?' (byte 63)
        /// </summary>
        public const byte QUESTION_MARK = 0b00111111;
        /// <summary>
        /// At Symbol = '@' (byte 64)
        /// </summary>
        public const byte AT_SYMBOL = 0b01000000;
        /// <summary>
        /// A = 'A' (byte 65)
        /// </summary>
        public const byte A = 0b01000001;
        /// <summary>
        /// B = 'B' (byte 66)
        /// </summary>
        public const byte B = 0b01000010;
        /// <summary>
        /// C = 'C' (byte 67)
        /// </summary>
        public const byte C = 0b01000011;
        /// <summary>
        /// D = 'D' (byte 68)
        /// </summary>
        public const byte D = 0b01000100;
        /// <summary>
        /// E = 'E' (byte 69)
        /// </summary>
        public const byte E = 0b01000101;
        /// <summary>
        /// E = 'E' (byte 70)
        /// </summary>
        public const byte F = 0b01000110;
        /// <summary>
        /// G = 'G' (byte 71)
        /// </summary>
        public const byte G = 0b01000111;
        /// <summary>
        /// H = 'H' (byte 72)
        /// </summary>
        public const byte H = 0b01001000;
        /// <summary>
        /// I = 'I' (byte 73)
        /// </summary>
        public const byte I = 0b01001001;
        /// <summary>
        /// J = 'J' (byte 74)
        /// </summary>
        public const byte J = 0b01001010;
        /// <summary>
        /// K = 'K' (byte 75)
        /// </summary>
        public const byte K = 0b01001011;
        /// <summary>
        /// L = 'L' (byte 76)
        /// </summary>
        public const byte L = 0b01001100;
        /// <summary>
        /// M = 'M' (byte 77)
        /// </summary>
        public const byte M = 0b01001101;
        /// <summary>
        /// N = 'N' (byte 78)
        /// </summary>
        public const byte N = 0b01001110;
        /// <summary>
        /// O = 'O' (byte 79)
        /// </summary>
        public const byte O = 0b01001111;
        /// <summary>
        /// P = 'P' (byte 80)
        /// </summary>
        public const byte P = 0b01010000;
        /// <summary>
        /// Q = 'Q' (byte 81)
        /// </summary>
        public const byte Q = 0b01010001;
        /// <summary>
        /// R = 'R' (byte 82)
        /// </summary>
        public const byte R = 0b01010010;
        /// <summary>
        /// S = 'S' (byte 83)
        /// </summary>
        public const byte S = 0b01010011;
        /// <summary>
        /// T = 'T' (byte 84)
        /// </summary>
        public const byte T = 0b01010100;
        /// <summary>
        /// U = 'U' (byte 85)
        /// </summary>
        public const byte U = 0b01010101;
        /// <summary>
        /// V = 'V' (byte 86)
        /// </summary>
        public const byte V = 0b01010110;
        /// <summary>
        /// W = 'W' (byte 87)
        /// </summary>
        public const byte W = 0b01010111;
        /// <summary>
        /// X = 'X' (byte 88)
        /// </summary>
        public const byte X = 0b01011000;
        /// <summary>
        /// Y = 'Y' (byte 89)
        /// </summary>
        public const byte Y = 0b01011001;
        /// <summary>
        /// Z = 'Z' (byte 90)
        /// </summary>
        public const byte Z = 0b01011010;
        /// <summary>
        /// Opening bracket = '[' (byte 91)
        /// </summary>
        public const byte OPENING_BRACKET = 0b01011011;
        /// <summary>
        /// Backslash = '\' (byte 92)
        /// </summary>
        public const byte BACKSLASH = 0b01011100;
        /// <summary>
        /// Closing bracket = ']' (byte 93)
        /// </summary>
        public const byte CLOSING_BRACKET = 0b01011101;
        /// <summary>
        /// Caret - circumflex = '^' (byte 94)
        /// </summary>
        public const byte CARET  = 0b01011110;
        /// <summary>
        /// Underscore= '_' (byte 95)
        /// </summary>
        public const byte UNDERSCORE = 0b01011111;
        /// <summary>
        /// Grave accent Grave_accent = '`' (byte 96)
        /// </summary>
        public const byte GRAVE_ACCENT = 0b01100000;
        /// <summary>
        /// a = 'a' (byte 97)
        /// </summary>
        public const byte a = 0b01100001;
        /// <summary>
        /// b = 'b' (byte 98)
        /// </summary>
        public const byte b = 0b01100010;
        /// <summary>
        /// c = 'c' (byte 99)
        /// </summary>
        public const byte c = 0b01100011;
        /// <summary>
        /// d = 'd' (byte 100)
        /// </summary>
        public const byte d = 0b01100100;
        /// <summary>
        /// e = 'e' (byte 101)
        /// </summary>
        public const byte e = 0b01100101;
        /// <summary>
        /// f = 'f' (byte 102)
        /// </summary>
        public const byte f = 0b01100110;
        /// <summary>
        /// g = 'g' (byte 103)
        /// </summary>
        public const byte g = 0b01100111;
        /// <summary>
        /// h = 'h' (byte 104)
        /// </summary>
        public const byte h = 0b01101000;
        /// <summary>
        /// i = 'i' (byte 105)
        /// </summary>
        public const byte i = 0b01101001;
        /// <summary>
        /// j = 'j' (byte 106)
        /// </summary>
        public const byte j = 0b01101010;
        /// <summary>
        /// k = 'k' (byte 107)
        /// </summary>
        public const byte k = 0b01101011;
        /// <summary>
        /// l = 'l' (byte 108)
        /// </summary>
        public const byte l = 0b01101100;
        /// <summary>
        /// m = 'm' (byte 109)
        /// </summary>
        public const byte m = 0b01101101;
        /// <summary>
        /// n = 'n' (byte 110)
        /// </summary>
        public const byte n = 0b01101110;
        /// <summary>
        /// o = 'o' (byte 111)
        /// </summary>
        public const byte o = 0b01101111;
        /// <summary>
        /// p = 'p' (byte 112)
        /// </summary>
        public const byte p = 0b01110000;
        /// <summary>
        /// q = 'q' (byte 113)
        /// </summary>
        public const byte q = 0b01110001;
        /// <summary>
        /// r = 'r' (byte 114)
        /// </summary>
        public const byte r = 0b01110010;
        /// <summary>
        /// s = 's' (byte 115)
        /// </summary>
        public const byte s = 0b01110011;
        /// <summary>
        /// t = 't' (byte 116)
        /// </summary>
        public const byte t = 0b01110100;
        /// <summary>
        /// u = 'u' (byte 117)
        /// </summary>
        public const byte u = 0b01110101;
        /// <summary>
        /// v = 'v' (byte 118)
        /// </summary>
        public const byte v = 0b01110110;
        /// <summary>
        /// w = 'w' (byte 119)
        /// </summary>
        public const byte w = 0b01110111;
        /// <summary>
        /// x = 'x' (byte 120)
        /// </summary>
        public const byte x = 0b01111000;
        /// <summary>
        /// y = 'y' (byte 121)
        /// </summary>
        public const byte y = 0b01111001;
        /// <summary>
        /// z = 'z' (byte 122)
        /// </summary>
        public const byte z = 0b01111010;
        /// <summary>
        /// Opening brace = '{' (byte 123)
        /// </summary>
        public const byte OPENING_BRACE = 0b01111011;
        /// <summary>
        /// Vertical bar (pipe) = '|' (byte 124)
        /// </summary>
        public const byte VERTICAL_BAR = 0b01111100;
        /// <summary>
        /// Closing brace = '}' (byte 125)
        /// </summary>
        public const byte CLOSING_BRACE = 0b01111101;
        /// <summary>
        /// Equivalency sign - tilde = '~' (byte 126)
        /// </summary>
        public const byte TILDE = 0b01111110;
        /// <summary>
        /// Delete = '' (byte 127)
        /// </summary>
        public const byte DELETE = 0b01111111;
    }
}
