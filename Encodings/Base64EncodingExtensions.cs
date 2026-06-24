using System;
using System.Collections.Generic;
using System.Text;

namespace AllVerge.SystemPrimitives.Encodings
{
    public static class Base64EncodingExtensions
    {
        /// <summary>
        /// Encodes <paramref name="decoded"/> as a base-64 encoded string.
        /// </summary>
        /// <param name="decoded">The string to encode.</param>
        /// <returns>The encoded string.</returns>
        public static string Base64Encode(this string decoded)
        {
            var plainTextBytes = Encoding.UTF8.GetBytes(decoded);
            return Convert.ToBase64String(plainTextBytes);
        }

        /// <summary>
        /// Decodes <paramref name="encoded"/>, a base-64 encoded string.
        /// </summary>
        /// <param name="encoded">The encoded string to decode.</param>
        /// <returns>The decoded string.</returns>
        public static string Base64Decode(this string encoded)
        {
            var base64EncodedBytes = Convert.FromBase64String(encoded);
            return Encoding.UTF8.GetString(base64EncodedBytes);
        }

        /// <summary>
        /// Encodes <paramref name="decoded"/> as a base-64 url encoded string.
        /// </summary>
        /// <param name="decoded"></param>
        /// <returns>The encoded string.</returns>
        /// <remarks>
        /// <seealso cref="http://tools.ietf.org/html/draft-ietf-jose-json-web-signature-08#appendix-C"/>
        /// </remarks>
        public static string Base64UrlEncode(this string decoded)
        {
            string s = decoded.Base64Encode(); // Regular base64 encoder
            s = s.Split('=')[0]; // Remove any trailing '='s
            s = s.Replace('+', '-'); // 62nd char of encoding
            s = s.Replace('/', '_'); // 63rd char of encoding
            return s;
        }

        /// <summary>
        /// Decodes <paramref name="encoded"/>, a base-64 url encoded string.
        /// </summary>
        /// <param name="encoded"></param>
        /// <returns>>The decoded string.</returns>
        /// <remarks>
        /// <seealso cref="http://tools.ietf.org/html/draft-ietf-jose-json-web-signature-08#appendix-C"/>
        /// </remarks>
        public static string Base64UrlDecode(this string encoded)
        {
            string s = encoded;
            s = s.Replace('-', '+'); // 62nd char of encoding
            s = s.Replace('_', '/'); // 63rd char of encoding
            switch (s.Length % 4) // Pad with trailing '='s
            {
                case 0: break; // No pad chars in this case
                case 2: s += "=="; break; // Two pad chars
                case 3: s += "="; break; // One pad char
                default:
                    throw new ArgumentException("Illegal base64url string!", "encoded");
            }
            return s.Base64Decode(); // Standard base64 decoder
        }
    }
}
