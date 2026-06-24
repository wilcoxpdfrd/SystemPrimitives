using System;

namespace System.Text
{
    public struct ControlChars
    {
        /// <summary>
        /// NULL - 0
        /// </summary>
        public const byte NULL = 0b00000000; 
        /// <summary>
        /// Start of Heading = (byte)1
        /// </summary>
        public const byte START_OF_HEADING = 0b00000001; 
        /// <summary>
        /// Start of Text = = (byte)2
        /// </summary>
        public const byte START_OF_TEXT = 0b00000010;
        /// <summary>
        /// End of Text = (byte)3
        /// </summary>
        public const byte END_OF_TEXT = 0b00000011;
        /// <summary>
        /// End of Transmission = (byte)4
        /// </summary>
        public const byte END_OF_TRANSMISSION = 0b00000100;
        /// <summary>
        /// Enquiry = (byte)5
        /// </summary>
        public const byte ENQUIRY = 0b00000101;
        /// <summary>
        /// Acknowledgement = (byte)6
        /// </summary>
        public const byte ACKNOWLEDGEMENT = 0b00000110;
        /// <summary>
        /// Bell = (byte)7
        /// </summary>
        public const byte BELL = 0b00000111;
        /// <summary>
        /// Backspace = (byte)8
        /// </summary>
        public const byte BACK_SPACE = 0b00001000;
        /// <summary>
        /// Horizontal Tab = (byte)9
        /// </summary>
        public const byte HORIZONTAL_TAB = 0b00001001;
        /// <summary>
        /// Line Feed = (byte)10
        /// </summary>
        public const byte LINE_FEED = 0b00001010;
        /// <summary>
        /// Vertical Tab = (byte)11
        /// </summary>
        public const byte VERTICAL_TAB = 0b00001011;
        /// <summary>
        /// Form Feed = (byte)12
        /// </summary>
        public const byte FORM_FEED = 0b00001100;
        /// <summary>
        /// Carriage Return = (byte)13
        /// </summary>
        public const byte CARRIAGE_RETURN = 0b00001101;
        /// <summary>
        /// Shift Out / X-On = (byte)14
        /// </summary>
        public const byte SHIFT_OUT = 0b00001110;
        /// <summary>
        /// Shift In / X-Off = (byte)15
        /// </summary>
        public const byte SHIFT_IN = 0b00001111;
        /// <summary>
        /// Data Line Escape = (byte)16
        /// </summary>
        public const byte DATA_LINE_ESCAPE = 0b00010000;
        /// <summary>
        /// Device Control 1 (oft. XON) = (byte)q7
        /// </summary>
        public const byte DEVICE_CONTROL_1 = 0b00010001;
        /// <summary>
        /// Device Control 2 = (byte)18
        /// </summary>
        public const byte DEVICE_CONTROL_2 = 0b00010010;
        /// <summary>
        /// Device Control 3 (oft. XOFF) = (byte)19
        /// </summary>
        public const byte DEVICE_CONTROL_3 = 0b00010011;
        /// <summary>
        /// Device Control 4 = (byte)20
        /// </summary>
        public const byte DEVICE_CONTROL_4 = 0b00010100;
        /// <summary>
        /// Negative Acknowledgement = (byte)21
        /// </summary>
        public const byte NEGATIVE_ACKNOWLEDGEMENT = 0b00010101;
        /// <summary>
        /// Synchronous Idle = (byte)22
        /// </summary>
        public const byte SYNCHRONOUS_IDLE = 0b00010110;
        /// <summary>
        /// End of Transmission Block = (byte)23
        /// </summary>
        public const byte END_OF_TRANSMITION_BLOCK = 0b00010111;
        /// <summary>
        /// Cancel = (byte)24
        /// </summary>
        public const byte CANCEL = 0b00011000;
        /// <summary>
        /// End of Medium = (byte)25
        /// </summary>
        public const byte END_OF_MEDIUM = 0b00011001;
        /// <summary>
        /// Substitute = (byte)26
        /// </summary>
        public const byte SUBSTITUTE = 0b00011010;
        /// <summary>
        /// Escape = (byte)27
        /// </summary>
        public const byte ESCAPE = 0b00011011;
        /// <summary>
        /// File Separator = (byte)28
        /// </summary>
        public const byte FILE_SEPARATOR = 0b00011100;
        /// <summary>
        /// Group Separator = (byte)29
        /// </summary>
        public const byte GROUP_SEPARATOR = 0b00011101;
        /// <summary>
        /// Record Separator = (byte)30
        /// </summary>
        public const byte RECORD_SEPARATOR = 0b00011110;
        /// <summary>
        /// Unit Separator = (byte)31
        /// </summary>
        public const byte UNIT_SEPARATOR = 0b00011111;
    }
}
