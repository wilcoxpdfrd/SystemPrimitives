using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace System.Text
{
    /// <summary>
    /// Contains <see cref="System.Char"/> extension methods.
    /// </summary>
    public static class CharExtensions
    {
        /// <summary>
        /// Checks whether <paramref name="char"/> is a valid alpha character.
        /// </summary>
        /// <param name="char"></param>
        /// <returns></returns>
        public static bool IsAlphaChar(this char @char)
        {
            return ((byte)@char).IsAlphaChar();
        }

        /// <summary>
        /// Checks whether <paramref name="@byte"/> is a valid alpha character.
        /// </summary>
        /// <param name="@byte"></param>
        /// <returns></returns>
        public static bool IsAlphaChar(this byte @byte)
        {
            return (CharTypesMap.Instance[@byte] & CharTypeMasks.AlphaChar) > 0;
        }

        /// <summary>
        /// Checks whether <paramref name="char"/> is a valid alpha-numeric character.
        /// </summary>
        /// <param name="char"></param>
        /// <returns></returns>
        public static bool IsAlphaNumericChar(this char @char)
        {
            return ((byte)@char).IsAlphaNumericChar();
        }

        /// <summary>
        /// Checks whether <paramref name="byte"/> is a valid alpha-numeric character.
        /// </summary>
        /// <param name="byte"></param>
        /// <returns></returns>
        public static bool IsAlphaNumericChar(this byte @byte)
        {
            return (CharTypesMap.Instance[@byte] & CharTypeMasks.AlphaNumericChar) > 0;
        }

        /// <summary>
        /// Checks whether <paramref name="char"/> is a valid text character.
        /// </summary>
        /// <param name="char"></param>
        /// <returns></returns>
        public static bool IsTextChar(this char @char)
        {
            return ((byte)@char).IsTextChar();
        }

        /// <summary>
        /// Checks whether <paramref name="byte"/> is a valid text character.
        /// </summary>
        /// <param name="byte"></param>
        /// <returns></returns>
        public static bool IsTextChar(this byte @byte)
        {
            return (CharTypesMap.Instance[@byte] & CharTypeMasks.TextChar) > 0;
        }

        /// <summary>
        /// Checks whether <paramref name="char"/> is a valid multiline text character.
        /// </summary>
        /// <param name="char"></param>
        /// <returns></returns>
        public static bool IsMultilineTextChar(this char @char)
        {
            return ((byte)@char).IsTextChar();
        }

        /// <summary>
        /// Checks whether <paramref name="byte"/> is a valid multiline text character.
        /// </summary>
        /// <param name="byte"></param>
        /// <returns></returns>
        public static bool IsMultilineTextChar(this byte @byte)
        {
            return (CharTypesMap.Instance[@byte] & CharTypeMasks.MultilineTextChar) > 0;
        }

        /// <summary>
        /// Checks whether <paramref name="char"/> is a valid attribute text character.
        /// </summary>
        /// <param name="char"></param>
        /// <returns></returns>
        public static bool IsAttributeTextChar(this char @char)
        {
            return ((byte)@char).IsAttributeTextChar();
        }

        /// <summary>
        /// Checks whether <paramref name="byte"/> is a valid attribute text character.
        /// </summary>
        /// <param name="byte"></param>
        /// <returns></returns>
        public static bool IsAttributeTextChar(this byte @byte)
        {
            return (CharTypesMap.Instance[@byte] & CharTypeMasks.AttributeTextChar) > 0;
        }

        /// <summary>
        /// Checks whether <paramref name="char"/> is a valid inline whitespace character.
        /// </summary>
        /// <param name="char"></param>
        /// <returns></returns>
        public static bool IsInlineWhtespaceChar(this char @char)
        {
            return ((byte)@char).IsInlineWhtespaceChar();
        }

        /// <summary>
        /// Checks whether <paramref name="@byte"/> is a valid inline whitespace character.
        /// </summary>
        /// <param name="@byte"></param>
        /// <returns></returns>
        public static bool IsInlineWhtespaceChar(this byte @byte)
        {
            return (CharTypesMap.Instance[@byte] & CharTypeMasks.InlineWhtespaceChar) > 0;
        }

        /// <summary>
        /// Checks whether <paramref name="char"/> is a valid whitespace character.
        /// </summary>
        /// <param name="char"></param>
        /// <returns></returns>
        public static bool IsWhiteSpaceChar(this char @char)
        {
            return ((byte)@char).IsWhiteSpaceChar();
        }

        /// <summary>
        /// Checks whether <paramref name="char"/> is a valid whitespace character.
        /// </summary>
        /// <param name="char"></param>
        /// <returns></returns>
        public static bool IsWhiteSpaceChar(this byte @byte)
        {
            return (CharTypesMap.Instance[@byte] & CharTypeMasks.WhiteSpaceChar) > 0;
        }

        /// <summary>
        /// Checks whether <paramref name="string"/> ends with <paramref name="char"/>.
        /// </summary>
        /// <param name="string"></param>
        /// <param name="char"></param>
        /// <returns></returns>
        public static bool EndsWith(this String @string, char @char)
        {
            if (@string.Length > 0)

                return @string[@string.Length - 1] == @char;

            return false;
        }
    }
}
