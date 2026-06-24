using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace System.Text
{
    public class CharTypesMap : IEnumerable<byte>
    {
        public static CharTypesMap Instance = new CharTypesMap();

        public byte this[byte index]
        {
            get
            {
                return charTypes[index];
            }
        }
        
        private static readonly byte[] charTypes = new byte[256];

        static CharTypesMap()
        {
            charTypes[ControlChars.NULL] = CharTypes.ControlChar;
            charTypes[ControlChars.START_OF_HEADING] = CharTypes.ControlChar;
            charTypes[ControlChars.START_OF_TEXT] = CharTypes.ControlChar;
            charTypes[ControlChars.END_OF_TEXT] = CharTypes.ControlChar;
            charTypes[ControlChars.END_OF_TRANSMISSION] = CharTypes.ControlChar;
            charTypes[ControlChars.ENQUIRY] = CharTypes.ControlChar;
            charTypes[ControlChars.ACKNOWLEDGEMENT] = CharTypes.ControlChar;
            charTypes[ControlChars.BELL] = CharTypes.ControlChar;
            charTypes[ControlChars.BACK_SPACE] = CharTypes.ControlChar;
            charTypes[ControlChars.HORIZONTAL_TAB] = CharTypes.TabChar;
            charTypes[ControlChars.LINE_FEED] = CharTypes.CRLFChar;
            charTypes[ControlChars.VERTICAL_TAB] = CharTypes.ControlChar;
            charTypes[ControlChars.FORM_FEED] = CharTypes.ControlChar;
            charTypes[ControlChars.CARRIAGE_RETURN] = CharTypes.CRLFChar;
            charTypes[ControlChars.SHIFT_OUT] = CharTypes.ControlChar;
            charTypes[ControlChars.SHIFT_IN] = CharTypes.ControlChar;
            charTypes[ControlChars.DATA_LINE_ESCAPE] = CharTypes.ControlChar;
            charTypes[ControlChars.DEVICE_CONTROL_1] = CharTypes.ControlChar;
            charTypes[ControlChars.DEVICE_CONTROL_2] = CharTypes.ControlChar;
            charTypes[ControlChars.DEVICE_CONTROL_3] = CharTypes.ControlChar;
            charTypes[ControlChars.DEVICE_CONTROL_4] = CharTypes.ControlChar;
            charTypes[ControlChars.NEGATIVE_ACKNOWLEDGEMENT] = CharTypes.ControlChar;
            charTypes[ControlChars.SYNCHRONOUS_IDLE] = CharTypes.ControlChar;
            charTypes[ControlChars.END_OF_TRANSMITION_BLOCK] = CharTypes.ControlChar;
            charTypes[ControlChars.CANCEL] = CharTypes.ControlChar;
            charTypes[ControlChars.END_OF_MEDIUM] = CharTypes.ControlChar;
            charTypes[ControlChars.SUBSTITUTE] = CharTypes.ControlChar;
            charTypes[ControlChars.ESCAPE] = CharTypes.ControlChar;
            charTypes[ControlChars.FILE_SEPARATOR] = CharTypes.ControlChar;
            charTypes[ControlChars.GROUP_SEPARATOR] = CharTypes.ControlChar;
            charTypes[ControlChars.RECORD_SEPARATOR] = CharTypes.ControlChar;
            charTypes[ControlChars.UNIT_SEPARATOR] = CharTypes.ControlChar;
            charTypes[PrintableChars.SPACE] = CharTypes.SpaceChar;
            charTypes[PrintableChars.EXCLAMATION_POINT] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.DOUBLE_QUOTE] = CharTypes.QuoteChar;
            charTypes[PrintableChars.NUMBER_SIGN] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.DECIMAL_SIGN] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.PERCENT_SIGN] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.AMPERSAND] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.SINGLE_QUOTE] = CharTypes.QuoteChar;
            charTypes[PrintableChars.OPEN_PARENTHESIS] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.CLOSE_PARENTHESIS] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.ASTERISK] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.PLUS] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.COMMA] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.HYPHEN] = CharTypes.NumericChar;
            charTypes[PrintableChars.PERIOD] = CharTypes.NumericChar;
            charTypes[PrintableChars.SLASH] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.ZERO] = CharTypes.NumericChar;
            charTypes[PrintableChars.ONE] = CharTypes.NumericChar;
            charTypes[PrintableChars.TWO] = CharTypes.NumericChar;
            charTypes[PrintableChars.THREE] = CharTypes.NumericChar;
            charTypes[PrintableChars.FOUR] = CharTypes.NumericChar;
            charTypes[PrintableChars.FIVE] = CharTypes.NumericChar;
            charTypes[PrintableChars.SIX] = CharTypes.NumericChar;
            charTypes[PrintableChars.SEVEN] = CharTypes.NumericChar;
            charTypes[PrintableChars.EIGHT] = CharTypes.NumericChar;
            charTypes[PrintableChars.NINE] = CharTypes.NumericChar;
            charTypes[PrintableChars.COLON] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.SEMI_COLON] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.LESS_THAN] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.EQUALS] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.GREATER_THAN] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.QUESTION_MARK] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.AT_SYMBOL] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.A] = CharTypes.WordChar;
            charTypes[PrintableChars.B] = CharTypes.WordChar;
            charTypes[PrintableChars.C] = CharTypes.WordChar;
            charTypes[PrintableChars.D] = CharTypes.WordChar;
            charTypes[PrintableChars.E] = CharTypes.WordChar;
            charTypes[PrintableChars.F] = CharTypes.WordChar;
            charTypes[PrintableChars.G] = CharTypes.WordChar;
            charTypes[PrintableChars.H] = CharTypes.WordChar;
            charTypes[PrintableChars.I] = CharTypes.WordChar;
            charTypes[PrintableChars.J] = CharTypes.WordChar;
            charTypes[PrintableChars.K] = CharTypes.WordChar;
            charTypes[PrintableChars.L] = CharTypes.WordChar;
            charTypes[PrintableChars.M] = CharTypes.WordChar;
            charTypes[PrintableChars.N] = CharTypes.WordChar;
            charTypes[PrintableChars.O] = CharTypes.WordChar;
            charTypes[PrintableChars.P] = CharTypes.WordChar;
            charTypes[PrintableChars.Q] = CharTypes.WordChar;
            charTypes[PrintableChars.R] = CharTypes.WordChar;
            charTypes[PrintableChars.S] = CharTypes.WordChar;
            charTypes[PrintableChars.T] = CharTypes.WordChar;
            charTypes[PrintableChars.U] = CharTypes.WordChar;
            charTypes[PrintableChars.V] = CharTypes.WordChar;
            charTypes[PrintableChars.W] = CharTypes.WordChar;
            charTypes[PrintableChars.X] = CharTypes.WordChar;
            charTypes[PrintableChars.Y] = CharTypes.WordChar;
            charTypes[PrintableChars.Z] = CharTypes.WordChar;
            charTypes[PrintableChars.OPENING_BRACKET] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.BACKSLASH] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.CLOSING_BRACKET] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.CARET] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.UNDERSCORE] = CharTypes.WordChar;
            charTypes[PrintableChars.GRAVE_ACCENT] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.a] = CharTypes.WordChar;
            charTypes[PrintableChars.b] = CharTypes.WordChar;
            charTypes[PrintableChars.c] = CharTypes.WordChar;
            charTypes[PrintableChars.d] = CharTypes.WordChar;
            charTypes[PrintableChars.e] = CharTypes.WordChar;
            charTypes[PrintableChars.f] = CharTypes.WordChar;
            charTypes[PrintableChars.g] = CharTypes.WordChar;
            charTypes[PrintableChars.h] = CharTypes.WordChar;
            charTypes[PrintableChars.i] = CharTypes.WordChar;
            charTypes[PrintableChars.j] = CharTypes.WordChar;
            charTypes[PrintableChars.k] = CharTypes.WordChar;
            charTypes[PrintableChars.l] = CharTypes.WordChar;
            charTypes[PrintableChars.m] = CharTypes.WordChar;
            charTypes[PrintableChars.n] = CharTypes.WordChar;
            charTypes[PrintableChars.o] = CharTypes.WordChar;
            charTypes[PrintableChars.p] = CharTypes.WordChar;
            charTypes[PrintableChars.q] = CharTypes.WordChar;
            charTypes[PrintableChars.r] = CharTypes.WordChar;
            charTypes[PrintableChars.s] = CharTypes.WordChar;
            charTypes[PrintableChars.t] = CharTypes.WordChar;
            charTypes[PrintableChars.u] = CharTypes.WordChar;
            charTypes[PrintableChars.v] = CharTypes.WordChar;
            charTypes[PrintableChars.w] = CharTypes.WordChar;
            charTypes[PrintableChars.x] = CharTypes.WordChar;
            charTypes[PrintableChars.y] = CharTypes.WordChar;
            charTypes[PrintableChars.z] = CharTypes.WordChar;
            charTypes[PrintableChars.OPENING_BRACE] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.VERTICAL_BAR] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.CLOSING_BRACE] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.TILDE] = CharTypes.PunctuationChar;
            charTypes[PrintableChars.DELETE] = CharTypes.PunctuationChar;
            charTypes[128] = CharTypes.WordChar;
            charTypes[129] = CharTypes.WordChar;
            charTypes[130] = CharTypes.WordChar;
            charTypes[131] = CharTypes.WordChar;
            charTypes[132] = CharTypes.WordChar;
            charTypes[133] = CharTypes.WordChar;
            charTypes[134] = CharTypes.WordChar;
            charTypes[135] = CharTypes.WordChar;
            charTypes[136] = CharTypes.WordChar;
            charTypes[137] = CharTypes.WordChar;
            charTypes[138] = CharTypes.WordChar;
            charTypes[139] = CharTypes.WordChar;
            charTypes[140] = CharTypes.WordChar;
            charTypes[141] = CharTypes.WordChar;
            charTypes[142] = CharTypes.WordChar;
            charTypes[143] = CharTypes.WordChar;
            charTypes[144] = CharTypes.WordChar;
            charTypes[145] = CharTypes.WordChar;
            charTypes[146] = CharTypes.WordChar;
            charTypes[147] = CharTypes.WordChar;
            charTypes[148] = CharTypes.WordChar;
            charTypes[149] = CharTypes.WordChar;
            charTypes[150] = CharTypes.WordChar;
            charTypes[151] = CharTypes.WordChar;
            charTypes[152] = CharTypes.WordChar;
            charTypes[153] = CharTypes.WordChar;
            charTypes[154] = CharTypes.WordChar;
            charTypes[155] = CharTypes.WordChar;
            charTypes[156] = CharTypes.WordChar;
            charTypes[157] = CharTypes.WordChar;
            charTypes[158] = CharTypes.WordChar;
            charTypes[159] = CharTypes.WordChar;
            charTypes[160] = CharTypes.WordChar;
            charTypes[161] = CharTypes.WordChar;
            charTypes[162] = CharTypes.WordChar;
            charTypes[163] = CharTypes.WordChar;
            charTypes[164] = CharTypes.WordChar;
            charTypes[165] = CharTypes.WordChar;
            charTypes[166] = CharTypes.WordChar;
            charTypes[167] = CharTypes.WordChar;
            charTypes[168] = CharTypes.WordChar;
            charTypes[169] = CharTypes.WordChar;
            charTypes[170] = CharTypes.WordChar;
            charTypes[171] = CharTypes.WordChar;
            charTypes[172] = CharTypes.WordChar;
            charTypes[173] = CharTypes.WordChar;
            charTypes[174] = CharTypes.WordChar;
            charTypes[175] = CharTypes.WordChar;
            charTypes[176] = CharTypes.WordChar;
            charTypes[177] = CharTypes.WordChar;
            charTypes[178] = CharTypes.WordChar;
            charTypes[179] = CharTypes.WordChar;
            charTypes[180] = CharTypes.WordChar;
            charTypes[181] = CharTypes.WordChar;
            charTypes[182] = CharTypes.WordChar;
            charTypes[183] = CharTypes.WordChar;
            charTypes[184] = CharTypes.WordChar;
            charTypes[185] = CharTypes.WordChar;
            charTypes[186] = CharTypes.WordChar;
            charTypes[187] = CharTypes.WordChar;
            charTypes[188] = CharTypes.WordChar;
            charTypes[189] = CharTypes.WordChar;
            charTypes[190] = CharTypes.WordChar;
            charTypes[191] = CharTypes.WordChar;
            charTypes[192] = CharTypes.WordChar;
            charTypes[193] = CharTypes.WordChar;
            charTypes[194] = CharTypes.WordChar;
            charTypes[195] = CharTypes.WordChar;
            charTypes[196] = CharTypes.WordChar;
            charTypes[197] = CharTypes.WordChar;
            charTypes[198] = CharTypes.WordChar;
            charTypes[199] = CharTypes.WordChar;
            charTypes[200] = CharTypes.WordChar;
            charTypes[201] = CharTypes.WordChar;
            charTypes[202] = CharTypes.WordChar;
            charTypes[203] = CharTypes.WordChar;
            charTypes[204] = CharTypes.WordChar;
            charTypes[205] = CharTypes.WordChar;
            charTypes[206] = CharTypes.WordChar;
            charTypes[207] = CharTypes.WordChar;
            charTypes[208] = CharTypes.WordChar;
            charTypes[209] = CharTypes.WordChar;
            charTypes[210] = CharTypes.WordChar;
            charTypes[211] = CharTypes.WordChar;
            charTypes[212] = CharTypes.WordChar;
            charTypes[213] = CharTypes.WordChar;
            charTypes[214] = CharTypes.WordChar;
            charTypes[215] = CharTypes.WordChar;
            charTypes[216] = CharTypes.WordChar;
            charTypes[217] = CharTypes.WordChar;
            charTypes[218] = CharTypes.WordChar;
            charTypes[219] = CharTypes.WordChar;
            charTypes[220] = CharTypes.WordChar;
            charTypes[221] = CharTypes.WordChar;
            charTypes[222] = CharTypes.WordChar;
            charTypes[223] = CharTypes.WordChar;
            charTypes[224] = CharTypes.WordChar;
            charTypes[225] = CharTypes.WordChar;
            charTypes[226] = CharTypes.WordChar;
            charTypes[227] = CharTypes.WordChar;
            charTypes[228] = CharTypes.WordChar;
            charTypes[229] = CharTypes.WordChar;
            charTypes[230] = CharTypes.WordChar;
            charTypes[231] = CharTypes.WordChar;
            charTypes[232] = CharTypes.WordChar;
            charTypes[233] = CharTypes.WordChar;
            charTypes[234] = CharTypes.WordChar;
            charTypes[235] = CharTypes.WordChar;
            charTypes[236] = CharTypes.WordChar;
            charTypes[237] = CharTypes.WordChar;
            charTypes[238] = CharTypes.WordChar;
            charTypes[239] = CharTypes.WordChar;
            charTypes[240] = CharTypes.WordChar;
            charTypes[241] = CharTypes.WordChar;
            charTypes[242] = CharTypes.WordChar;
            charTypes[243] = CharTypes.WordChar;
            charTypes[244] = CharTypes.WordChar;
            charTypes[245] = CharTypes.WordChar;
            charTypes[246] = CharTypes.WordChar;
            charTypes[247] = CharTypes.WordChar;
            charTypes[248] = CharTypes.WordChar;
            charTypes[249] = CharTypes.WordChar;
            charTypes[250] = CharTypes.WordChar;
            charTypes[251] = CharTypes.WordChar;
            charTypes[252] = CharTypes.WordChar;
            charTypes[253] = CharTypes.WordChar;
            charTypes[254] = CharTypes.WordChar;
            charTypes[255] = CharTypes.WordChar;
        }

        public byte[] ToArray()
        {
            return charTypes;
        }

        public IEnumerator<byte> GetEnumerator()
        {
            return ((IEnumerable<byte>)charTypes).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable<byte>)charTypes).GetEnumerator();
        }
    }
}
