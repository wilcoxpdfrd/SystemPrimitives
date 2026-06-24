using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace AllVerge.SystemPrimitives.Net
{
    /// <summary>
    /// <see cref="Uri"/> related utilities and extensions.
    /// </summary>
    public static class UriUtils
    {
        /// <summary>
        /// Uri scheme "about"
        /// </summary>
        public const string URI_SCHEME_ABOUT = "about";
        /// <summary>
        /// Uri scheme "urn"
        /// </summary>
        public const string URI_SCHEME_URN = "urn";
        private const String WILDCARD_TOKEN = "*";

        public static Uri WILDCARD_URI = new Uri($"{URI_SCHEME_ABOUT}:{WILDCARD_TOKEN}/{WILDCARD_TOKEN}");
        public static Uri TEMP_URI = new Uri($"{Uri.UriSchemeHttp}{Uri.SchemeDelimiter}tempuri.org");

        /// <summary>
        /// Creates a <see cref="Uri"/> with <inheritdoc cref="URI_SCHEME_URN"/> from <paramref name="name"/>.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static Uri CreateUriFromName(String name)
        {
            if (String.IsNullOrWhiteSpace(name))

                throw new ArgumentException("Parameter must have a value.", nameof(name));

            UriBuilder builder = new UriBuilder(name);

            if (builder.Scheme != "urn")
            {
                builder = new UriBuilder($"urn://{builder.Host}");
            }

            return builder.Uri;
        }

        public static String CreateUriOrWildCard(String baseUri, params String[] pathSegments)
        {
            String uri = CreateUri(baseUri, pathSegments);

            if (uri == WILDCARD_URI.AbsoluteUri)

                return WILDCARD_TOKEN;

            return uri;
        }

        public static String CreateUri(String baseUri, params String[] pathSegments)
        {
            if (String.IsNullOrWhiteSpace(baseUri))

                throw new ArgumentException("Parameter must have a value.", nameof(baseUri));

            if (baseUri == WILDCARD_TOKEN)

                baseUri = $"{URI_SCHEME_ABOUT}:{WILDCARD_TOKEN}/";

            return CreateUri(new Uri(baseUri), pathSegments).AbsoluteUri;
        }

        public static Uri CreateUri(Uri baseUri, params String[] pathSegments)
        {
            if (baseUri == null)

                throw new ArgumentNullException("Parameter must have a value.", nameof(baseUri));

            Uri uri;

            if (pathSegments.Length > 0)

                uri = new Uri(baseUri, String.Join("/", pathSegments));

            else

                uri = baseUri;

            return uri;
        }

        public static bool TryCreateUri(string absoluteOrRelativeUriString, out Uri absoluteOrRelativeUri)
        {
            if (Uri.TryCreate(absoluteOrRelativeUriString, UriKind.RelativeOrAbsolute, out absoluteOrRelativeUri))
            {
                return true;
            }

            return false;
        }

        public static bool TryCreateAbsoluteUri(string absoluteOrRelativeUriString, string baseUri, out Uri absoluteUri)
        {
            if (Uri.TryCreate(absoluteOrRelativeUriString, UriKind.RelativeOrAbsolute, out absoluteUri))
            {
                if (absoluteUri.IsAbsoluteUri)

                    return true;

                else
                {
                    if (Uri.TryCreate(new Uri(baseUri), absoluteOrRelativeUriString, out absoluteUri))

                        return true;

                }
            }
            else
            {
                if (File.Exists(absoluteOrRelativeUriString) && Uri.TryCreate(@"file://" + absoluteOrRelativeUriString, UriKind.Absolute, out absoluteUri))

                    return true;

                String fullPath = Path.GetFullPath(Path.Combine(baseUri, absoluteOrRelativeUriString));

                if (File.Exists(fullPath) && Uri.TryCreate(@"file://" + fullPath, UriKind.Absolute, out absoluteUri))

                    return true;
            }

            return false;
        }

        /// <summary>
        /// Gets the escaped Scheme, Host, and Port components of <paramref name="uri"/>.
        /// </summary>
        /// <param name="uri"></param>
        /// <returns></returns>
        public static Uri ToBaseAddressUri(this Uri uri)
        {
            if (uri.IsAbsoluteUri)

                return new Uri(uri.GetLeftPart(UriPartial.Authority));

            else

                throw new ArgumentException("Parameter is not an absolute Uri.", nameof(uri));
        }

        /// <summary>
        /// Gets the escaped Scheme, Host, Port, LocalPath, and Query components (excluding Fragment) of <paramref name="uri"/>, or the UserInfo component depending on which is present.
        /// </summary>
        /// <param name="uri"></param>
        /// <returns></returns>
        public static Uri ToAddressUri(this Uri uri)
        {
            if (uri.IsAbsoluteUri)

                return new Uri(uri.GetComponents(UriComponents.HttpRequestUrl | UriComponents.UserInfo, UriFormat.UriEscaped));

            else

                throw new ArgumentException("Parameter is not an absolute Uri.", nameof(uri));
        }

        /// <summary>
        /// Gets the unescaped Scheme, UserInfo, Host, and Path and Query components of <paramref name="uri"/>.  Excludes Port and Fragment.
        /// </summary>
        /// <param name="uri"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException">throws if <paramref name="uri"/> is not an absolute <see cref="Uri"/>.</exception>
        public static Uri ToNamespaceUri(this Uri uri) //resourceUri
        {
            if (uri.IsAbsoluteUri)

                return new Uri(uri.GetComponents(UriComponents.Scheme | UriComponents.UserInfo | UriComponents.Host | UriComponents.PathAndQuery, UriFormat.SafeUnescaped));

            else

                throw new ArgumentException("Parameter is not an absolute Uri.", nameof(uri));
        }

        public static Uri ToAbsoluteUri(this Uri uri)
        {
            if (uri.IsAbsoluteUri)

                return uri;

            else

                throw new ArgumentException("Parameter is not an absolute Uri.", nameof(uri));
        }

        public static String ToSafeUnescapedHostAndPathString(this Uri uri)
        {
            if (uri.IsAbsoluteUri)

                return uri.Host + "/" + uri.GetComponents(UriComponents.Path, UriFormat.SafeUnescaped);

            else

                return uri.ToString().TrimStart('/').Replace("/", "%2f");
        }

        public static String ToBaseOfPathName(this Uri uri, String defaultName)
        {
            string[] segments;

            if (!uri.IsAbsoluteUri)

                uri = new Uri(TEMP_URI, uri);

            segments = uri.Segments;

            if (segments == null)

                segments = new string[0];

            else

                segments = segments.SkipWhile(s => s == "/").ToArray();

            if (segments.Length == 0)

                return defaultName;

            return uri.Segments.First().TrimStart('/');
        }

        /// <summary>
        /// Gets the <see cref="System.Uri"/> whose path is the parent path of <paramref name="uri"/>.
        /// </summary>
        /// <param name="uri">The starting <see cref="System.Uri"/> for the operation.</param>
        /// <param name="parentUri">The <see cref="System.Uri"/> whose path is the parent path of <paramref name="uri"/>.</param>
        /// <returns>true if the <paramref name="parentUri"/> was successfully formed.</returns>
        /// <remarks>
        /// If <paramref name="uri"/> is a resource name, the <paramref name="parentUri"/> output will be the path of the named resource.
        /// If <paramref name="uri"/> is a resource path, the <paramref name="parentUri"/> output will be the parent path of the resource path.
        /// </remarks>
        public static bool TryGetParentUri(this Uri uri, out Uri parentUri)
        {
            parentUri = null;

            if (uri.IsAbsoluteUri)
            {
                if (uri.Segments.Length >= 0)
                {
                    UriBuilder b = new UriBuilder(uri.GetComponents(UriComponents.SchemeAndServer, UriFormat.SafeUnescaped));

                    b.Path = String.Join("/", uri.Segments.Take(uri.Segments.Length - 1));

                    if (b.Uri != uri)

                        parentUri = b.Uri;
                }
            }
            else
            {
                String[] segments = uri.ToString().Split('/');

                int s = segments.Length;

                if (String.IsNullOrWhiteSpace(segments[0]) ? s > 2 : s > 1)

                    parentUri = new Uri(String.Join("/", segments.Take(s - 1)), UriKind.Relative);
            }

            return parentUri != null;
        }

        public static bool TryGetFragment(this Uri uri, out String fragment)
        {
            if (uri.IsAbsoluteUri)
            {
                fragment = uri.Fragment;

                if (!String.IsNullOrWhiteSpace(fragment))
                {
                    fragment = fragment.TrimStart('#');

                    return fragment.Length > 0;
                }
            }

            fragment = null;

            return false;
        }

        /// <summary>
        /// Attempts to get the path to a resource.
        /// </summary>
        /// <param name="uri">The resource <see cref="Uri"/>.</param>
        /// <param name="resourcePath">The path including the last segment that ends with a "/".</param>
        /// <param name="normalize">Causes the the slashes ('/') in the resourcePath to be replaced with dashes ('-').</param>
        /// <returns>true if the resource is an absolute Uri; otherwise false.</returns>
        public static bool TryGetResourcePath(this Uri uri, out String resourcePath, bool normalize = true)
        {
            if (uri.IsAbsoluteUri)
            {
                uri = uri.ToNamespaceUri();

                String[] pathSegments = uri.Segments;

                if (pathSegments.Length > 0)
                {
                    pathSegments = pathSegments.TakeWhile(s => s.EndsWith("/")).Where(s => s.Length > 1).Select(s => s.TrimEnd('/')).ToArray();

                    if (normalize)

                        resourcePath = String.Join("-", pathSegments);

                    else

                        resourcePath = String.Join("/", pathSegments);

                    return resourcePath.Length > 0;
                }
            }

            resourcePath = null;

            return false;
        }

        /// <summary>
        /// Attempts to get the name of a resource.
        /// </summary>
        /// <param name="uri">The resource <see cref="Uri"/>.</param>
        /// <param name="resourceUriAndPath">The resource Uri and path including the last segment that ends with a "/".</param>
        /// <param name="resourceName">The name of the resource.</param>
        /// <param name="normalize">Causes dots ('.') in the resourcePath to be replaced with dashes ('-').</param>
        /// <remarks>
        /// The name of a resource is either a resource fragment, 
        /// or the last segment of the resource path that does not end with a slash ('/') character.
        /// </remarks>
        /// <returns>true if the resource is an absolute Uri; otherwise false.</returns>
        public static bool TryGetResourceName(this Uri uri, out Uri resourceUriAndPath, out String resourceName, bool normalize = true)
        {
            if (uri.IsAbsoluteUri)
            {
                resourceName = uri.Fragment;

                if (!String.IsNullOrWhiteSpace(resourceName))
                {
                    if (normalize)

                        resourceName = resourceName.Replace('.', '-');

                    resourceUriAndPath = uri.ToNamespaceUri();

                    return true;
                }
                else
                {
                    uri = uri.ToNamespaceUri();

                    String[] pathSegments = uri.Segments;

                    if (pathSegments.Length > 0)
                    {
                        if (normalize)

                            resourceName = pathSegments.Last().Replace('.', '-');

                        else

                            resourceName = pathSegments.Last();

                        if (!resourceName.EndsWith("/") && uri.TryGetParentUri(out resourceUriAndPath))

                            return true;
                    }
                }
            }

            resourceUriAndPath = null;

            resourceName = null;

            return false;
        }

        public static bool TryAppendSuffixToResourceName(this Uri uri, String suffix, out Uri uriWithSuffixedName)
        {
            if (uri.IsAbsoluteUri)
            {
                if (!suffix.StartsWith("."))

                    suffix = "." + suffix;

                String fragment = uri.Fragment.TrimStart('#');

                uri = uri.ToNamespaceUri();

                UriBuilder builder = new UriBuilder(uri.GetLeftPart(UriPartial.Path));

                if (!builder.Path.EndsWith("/"))
                {
                    builder.Path += suffix;

                    if (!String.IsNullOrWhiteSpace(fragment))

                        builder.Fragment = fragment;
                }
                else

                    builder = null;

                if (builder != null)
                {
                    uriWithSuffixedName = builder.Uri;

                    return true;
                }
            }

            uriWithSuffixedName = null;
            
            return false;
        }

        public static bool TryReplaceResourceNameSuffix(this Uri uri, String fromSuffix, String toSuffix, out Uri uriWithSuffixedReplaced)
        {
            if (uri.IsAbsoluteUri)
            {
                if (!fromSuffix.StartsWith("."))

                    fromSuffix = "." + fromSuffix;

                if (!toSuffix.StartsWith("."))

                    toSuffix = "." + toSuffix;

                String fragment = uri.Fragment.TrimStart('#');

                uri = uri.ToNamespaceUri();

                UriBuilder builder = new UriBuilder(uri.GetLeftPart(UriPartial.Path));

                if (!builder.Path.EndsWith("/"))
                {
                    if (builder.Path.EndsWith(fromSuffix, StringComparison.InvariantCultureIgnoreCase))
                    {
                        builder.Path = builder.Path.Substring(0, builder.Path.Length - fromSuffix.Length) + toSuffix;

                        if (!String.IsNullOrWhiteSpace(fragment))
                        {
                            builder.Fragment = fragment;
                        }
                    }
                    else

                        builder = null;
                }
                else

                    builder = null;

                if (builder != null)
                {
                    uriWithSuffixedReplaced = builder.Uri;

                    return true;
                }
            }

            uriWithSuffixedReplaced = null;

            return false;
        }

        /// <summary>
        /// Attmpts to set <paramref name="uri"/> with <paramref name="fragment"/>.  
        /// </summary>
        /// <param name="uri"></param>
        /// <param name="fragment"></param>
        /// <param name="previousFragment"></param>
        /// <param name="unfragmentedUri"></param>
        /// <param name="fragmentedUri"></param>
        /// <remarks>
        /// If <paramref name="uri"/> is absolute, this method returns true; 
        /// the previous fragment, if any (or null otherwise), is returned via <paramref name="previousFragment"/>, 
        /// the unfragmented Uri is returned via <paramref name="unfragmentedUri"/>, 
        /// and the new Uri set with <paramref name="fragment"/> is returned via <paramref name="fragmentedUri"/>.
        /// </remarks>
        /// <returns></returns>
        public static bool TrySetFragment(this Uri uri, String fragment, out String previousFragment, out Uri unfragmentedUri, out Uri fragmentedUri)
        {
            if (uri.IsAbsoluteUri)
            {
                uri.TryGetFragment(out previousFragment);

                UriBuilder builder = new UriBuilder(uri.GetLeftPart(UriPartial.Path));

                unfragmentedUri = builder.Uri;

                builder.Fragment = fragment;

                fragmentedUri = builder.Uri;
            }
            else
            {
                previousFragment = null;

                unfragmentedUri = null;

                fragmentedUri = null;
            }

            return fragmentedUri != null;
        }

        /// <summary>
        /// Attmpts to concatenate to, or set, the fragment of <paramref name="uri"/> with <paramref name="fragment"/>.
        /// </summary>
        /// <param name="uri"></param>
        /// <param name="fragment"></param>
        /// <param name="previousFragment"></param>
        /// <param name="unfragmentedUri"></param>
        /// <param name="fragmentedUri"></param>
        /// <remarks>
        /// If <paramref name="uri"/> is absolute, this method returns true; 
        /// the previous fragment, if any (or null otherwise), is returned via <paramref name="previousFragment"/>, 
        /// the unfragmented Uri is returned via <paramref name="unfragmentedUri"/>, 
        /// and the new Uri set with <paramref name="fragment"/> is returned via <paramref name="fragmentedUri"/>.
        /// </remarks>
        /// <returns></returns>
        public static bool TryConcatenateOrSetFragment(this Uri uri, String fragment, out String previousFragment, out Uri unfragmentedUri, out Uri fragmentedUri)
        {
            if (uri.IsAbsoluteUri)
            {
                UriBuilder builder = new UriBuilder(uri.GetLeftPart(UriPartial.Path));

                unfragmentedUri = builder.Uri;

                if (uri.TryGetFragment(out previousFragment))

                    builder.Fragment = previousFragment +"/"+ fragment;

                else

                    builder.Fragment = fragment;

                fragmentedUri = builder.Uri;
            }
            else
            {
                previousFragment = null;

                unfragmentedUri = null;

                fragmentedUri = null;
            }

            return fragmentedUri != null;
        }

        public static Uri SetOrAppendQuery(this Uri uri, IEnumerable<KeyValuePair<string, StringValues>> parameters)
        {
            UriBuilder uriBuilder = new UriBuilder(uri);

            if (uriBuilder.Query != null && uriBuilder.Query.Length > 1)

                uriBuilder.Query = uriBuilder.Query.Substring(1) + "&" + parameters.GetUrlEncodedString();

            else

                uriBuilder.Query = parameters.GetUrlEncodedString();

            return uriBuilder.Uri;
        }

        private static String GetUrlEncodedString(this IEnumerable<KeyValuePair<string, StringValues>> parameters)
        {
            if (parameters != null)
            {
                StringBuilder sb = new StringBuilder();

                foreach (var q in parameters)
                {
                    if (q.Value.Count == 0)
                    {
                        if (sb.Length > 0)
                            sb.Append('&');
                        sb.Append(Uri.EscapeDataString(q.Key).Replace(' ', '+'));
                    }
                    else
                    {
                        foreach (String value in q.Value)
                        {
                            if (sb.Length > 0)
                                sb.Append('&');
                            sb.Append(Uri.EscapeDataString(q.Key).Replace(' ', '+'));
                            sb.Append('=');
                            sb.Append(Uri.EscapeDataString(value).Replace(' ', '+'));
                        }
                    }
                }

                return sb.ToString();
            }
            return null;
        }

        public static bool TryGetFileExtension(this Uri uri, out String ext)
        {
            if (uri.IsAbsoluteUri)

                ext = Path.GetExtension(uri.LocalPath);

            else

                ext = null;

            return !String.IsNullOrEmpty(ext);
        }

        public static bool TryGetFileExtension(this Uri uri, out String ext, out int? extVersion)
        {
            if (uri.IsAbsoluteUri)
            {
                ext = Path.GetExtension(uri.LocalPath);

                if (!String.IsNullOrEmpty(ext))
                {
                    string previousExt = Path.GetExtension(uri.LocalPath.TrimEnd(ext.ToArray()));

                    if (!String.IsNullOrEmpty(previousExt))
                    {
                        if (int.TryParse(previousExt.TrimStart('.'), out int version))

                            extVersion = version;

                        else

                            extVersion = null;
                    }
                    else

                        extVersion = null;
                }
                else

                    extVersion = null;
            }
            else
            {
                ext = null;

                extVersion = null;
            }

            return !String.IsNullOrEmpty(ext);
        }

        private static bool TryGetNextBackupExtension(string extension, int extensionVersion, int numberOfBackupstoKeep, out string nextExtensionVersion)
        {
            if (extension != null)
            {
                extensionVersion++;

                extensionVersion = extensionVersion % numberOfBackupstoKeep;

                nextExtensionVersion = $".{extensionVersion}{extension}";

                return true;
            }

            nextExtensionVersion = null;

            return false;
        }

        public static bool TryBackup(this Uri uri, int numberOfBackupstoKeep)
        {
            if (uri != null && uri.IsFile)
            {
                if (File.Exists(uri.LocalPath) && uri.TryGetFileExtension(out String extension, out int? extensionVersion))
                {
                    int version = extensionVersion ?? 0;
                    int checks = 0;

                    while (true)
                    {
                        if (TryGetNextBackupExtension(extension, version, numberOfBackupstoKeep, out String backupExtension) &&
                            uri.TryReplaceResourceNameSuffix(extension, backupExtension, out Uri backupUri))
                        {
                            if (File.Exists(backupUri.LocalPath) && checks < numberOfBackupstoKeep)
                            {
                                version++;
                                checks++;
                                continue;
                            }

                            File.Copy(uri.LocalPath, backupUri.LocalPath, true);

                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public static void ValidateUriArgument(string value, string parameterName)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException(parameterName);
            }

            Uri u;

            if (!TryCreateUri(value, out u))

                throw new 
                    ArgumentException(
                        ASPR.Format(
                            ASPR.ExternalResources_Invalid_URI_Parameter, parameterName, parameterName));
        }

        public static string UrlPathEncode(string str)
        {
            if (str == null)
            {
                return null;
            }
            int num = str.IndexOf('?');
            if (num >= 0)
            {
                return UrlPathEncode(str.Substring(0, num)) + str.Substring(num);
            }
            return UrlEncodeSpaces(UrlEncodeNonAscii(str, Encoding.UTF8));
        }

        private static string UrlEncodeSpaces(string str)
        {
            if (str != null && str.IndexOf(' ') >= 0)
            {
                str = str.Replace(" ", "%20");
            }
            return str;
        }

        private static string UrlEncodeNonAscii(string str, Encoding e)
        {
            if (string.IsNullOrEmpty(str))
            {
                return str;
            }
            if (e == null)
            {
                e = Encoding.UTF8;
            }
            byte[] array = e.GetBytes(str);
            array = UrlEncodeBytesToBytesInternalNonAscii(array, 0, array.Length, false);
            return Encoding.ASCII.GetString(array);
        }

        private static byte[] UrlEncodeBytesToBytesInternalNonAscii(byte[] bytes, int offset, int count, bool alwaysCreateReturnValue)
        {
            int num = 0;
            for (int i = 0; i < count; i++)
            {
                if (IsNonAsciiByte(bytes[offset + i]))
                {
                    num++;
                }
            }
            if (!alwaysCreateReturnValue && num == 0)
            {
                return bytes;
            }
            byte[] array = new byte[count + num * 2];
            int num2 = 0;
            for (int j = 0; j < count; j++)
            {
                byte b = bytes[offset + j];
                if (IsNonAsciiByte(b))
                {
                    array[num2++] = 37;
                    array[num2++] = (byte)IntToHex(b >> 4 & 15);
                    array[num2++] = (byte)IntToHex((int)(b & 15));
                }
                else
                {
                    array[num2++] = b;
                }
            }
            return array;
        }

        private static bool IsNonAsciiByte(byte b)
        {
            return b >= 127 || b < 32;
        }

        private static char IntToHex(int n)
        {
            if (n <= 9)
            {
                return (char)(n + 48);
            }
            return (char)(n - 10 + 97);
        }

        public static string UrlDecode(string urlString, Encoding e)
        {
            if (urlString == null)
            {
                return null;
            }
            return UrlDecodeStringFromStringInternal(urlString, e);
        }

        private static string UrlDecodeStringFromStringInternal(string s, Encoding e)
        {
            int length = s.Length;
            UrlDecoder urlDecoder = new UrlDecoder(length, e);
            int i = 0;
            while (i < length)
            {
                char c = s[i];
                if (c == '+')
                {
                    c = ' ';
                    goto IL_106;
                }
                if (c != '%' || i >= length - 2)
                {
                    goto IL_106;
                }
                if (s[i + 1] == 'u' && i < length - 5)
                {
                    int num = HexToInt(s[i + 2]);
                    int num2 = HexToInt(s[i + 3]);
                    int num3 = HexToInt(s[i + 4]);
                    int num4 = HexToInt(s[i + 5]);
                    if (num < 0 || num2 < 0 || num3 < 0 || num4 < 0)
                    {
                        goto IL_106;
                    }
                    c = (char)(num << 12 | num2 << 8 | num3 << 4 | num4);
                    i += 5;
                    urlDecoder.AddChar(c);
                }
                else
                {
                    int num5 = HexToInt(s[i + 1]);
                    int num6 = HexToInt(s[i + 2]);
                    if (num5 < 0 || num6 < 0)
                    {
                        goto IL_106;
                    }
                    byte b = (byte)(num5 << 4 | num6);
                    i += 2;
                    urlDecoder.AddByte(b);
                }
                IL_120:
                i++;
                continue;
                IL_106:
                if ((c & 'ﾀ') == '\0')
                {
                    urlDecoder.AddByte((byte)c);
                    goto IL_120;
                }
                urlDecoder.AddChar(c);
                goto IL_120;
            }
            return urlDecoder.GetString();
        }

        private static int HexToInt(char h)
        {
            if (h >= '0' && h <= '9')
            {
                return (int)(h - '0');
            }
            if (h >= 'a' && h <= 'f')
            {
                return (int)(h - 'a' + '\n');
            }
            if (h < 'A' || h > 'F')
            {
                return -1;
            }
            return (int)(h - 'A' + '\n');
        }

        private class UrlDecoder
        {
            private int _bufferSize;

            private int _numChars;

            private char[] _charBuffer;

            private int _numBytes;

            private byte[] _byteBuffer;

            private Encoding _encoding;

            private void FlushBytes()
            {
                if (this._numBytes > 0)
                {
                    this._numChars += this._encoding.GetChars(this._byteBuffer, 0, this._numBytes, this._charBuffer, this._numChars);
                    this._numBytes = 0;
                }
            }

            internal UrlDecoder(int bufferSize, Encoding encoding)
            {
                this._bufferSize = bufferSize;
                this._encoding = encoding;
                this._charBuffer = new char[bufferSize];
            }

            internal void AddChar(char ch)
            {
                if (this._numBytes > 0)
                {
                    this.FlushBytes();
                }
                char[] arg_27_0 = this._charBuffer;
                int numChars = this._numChars;
                this._numChars = numChars + 1;
                arg_27_0[numChars] = ch;
            }

            internal void AddByte(byte b)
            {
                if (this._byteBuffer == null)
                {
                    this._byteBuffer = new byte[this._bufferSize];
                }
                byte[] arg_31_0 = this._byteBuffer;
                int numBytes = this._numBytes;
                this._numBytes = numBytes + 1;
                arg_31_0[numBytes] = b;
            }

            internal string GetString()
            {
                if (this._numBytes > 0)
                {
                    this.FlushBytes();
                }
                if (this._numChars > 0)
                {
                    return new string(this._charBuffer, 0, this._numChars);
                }
                return string.Empty;
            }
        }
    }
}
