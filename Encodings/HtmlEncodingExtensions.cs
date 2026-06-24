using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace AllVerge.SystemPrimitives.Encodings
{
    public static class HtmlEncodingExtensions
    {
        /// <summary>
        ///  Converts a string to an HTML-encoded string.
        /// </summary>
        /// <param name="html"> The string to encode.</param>
        /// <returns>An encoded string.</returns>
        public static string HtmlEncode(this string html)
        {
            return WebUtility.HtmlEncode(html);
        }

        /// <summary>
        /// Converts a string that has been HTML-encoded for HTTP transmission into a decoded string.
        /// </summary>
        /// <param name="encoded">The string to decode.</param>
        /// <returns>A decoded string.</returns>
        public static string HtmlDecode(this string encoded)
        {
            return WebUtility.HtmlDecode(encoded);
        }
    }
}
