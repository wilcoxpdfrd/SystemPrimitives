using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace AllVerge.SystemPrimitives.Net
{
    using AllVerge.SystemPrimitives.Net.Mime;

    public static class ResourceCacheExtensions
    {
        private static Object lockObj = new object();

        public static object LockObj
        {
            get
            {
                return lockObj;
            }
        }

        private static Dictionary<String, String> CACHE_PATH_MAP = new Dictionary<string, string>();

        private static Dictionary<Uri, Tuple<Uri, Object>> RESOURCE_URI_TO_RESOURCE_FQNURI_MAP = 
            new Dictionary<Uri, Tuple<Uri, Object>>();

        public static void DownloadResourceAndGetResourceMediaType(this Uri resourceLocatorUri, Uri resourceCachePathUri, out Stream resourceStream, out String resourceMediaType, out String resourceMediaTypeVariant, out Encoding resourceEncoding)
        {
            resourceMediaType = resourceLocatorUri.DownloadResource(out resourceStream, out resourceMediaTypeVariant, out resourceEncoding);

            resourceLocatorUri.TryCacheResource(resourceCachePathUri, resourceStream, resourceEncoding, true);
        }

        public static String DownloadResourceAndGetNormalizedResourceMediaType(this Uri resourceUri, Uri resourceCachePathUri, out Stream resourceStream, out String resourceMediaTypeVariant, out Encoding resourceEncoding)
        {
            String resourceContentType = resourceUri.DownloadResource(out resourceStream, out resourceMediaTypeVariant, out resourceEncoding);

            resourceUri.TryCacheResource(resourceCachePathUri, resourceStream, resourceEncoding, true);

            String resourceFileExtension;

            String normalizedResourceContentType;

            if (resourceUri.TryGetFileExtension(out resourceFileExtension) && MediaTypes.TryGetNormalizedResourceMediaTypeForFileExtension(resourceFileExtension, out normalizedResourceContentType))

                return normalizedResourceContentType;

            return null;
        }

        private static String DownloadResource(this Uri resourceUri, out Stream resourceStream, out String resourceMediaTypeVariant, out Encoding resourceEncoding)
        {
            WebRequest request = WebRequest.Create(resourceUri);

            request.Timeout = 30 * 1000;

            WebResponse response = request.GetResponse();

            MemoryStream s = new MemoryStream();

            using (Stream stream = response.GetResponseStream())
            {
                stream.CopyTo(s);
            }

            s.Seek(0, SeekOrigin.Begin);

            resourceStream = s;

            if (resourceUri.Scheme == "file")
            {
                resourceMediaTypeVariant = null;
                resourceEncoding = Encoding.UTF8;

                if (resourceUri.TryGetFileExtension(out String resourceFileExtension) && MediaTypes.TryGetNormalizedResourceMediaTypeForFileExtension(resourceFileExtension, out String normalizedResourceContentType))

                    return normalizedResourceContentType;

                return null;
            }
            else

                return MediaTypes.ParseMediaType(response.ContentType, out resourceMediaTypeVariant, out resourceEncoding);
        }

        public static void TryCacheResource(this Uri resourceLocatorUri, Uri resourceCachePathUri, Stream resourceStream, Encoding encoding, bool overwrite)
        {
            if (resourceCachePathUri != null)
            {
                Uri resourceCacheDescriptionUri = GetCachePathUri(resourceLocatorUri, resourceCachePathUri);

                if (File.Exists(resourceCacheDescriptionUri.LocalPath))
                {
                    if (overwrite)

                        File.Delete(resourceCacheDescriptionUri.LocalPath);
                }

                if (!File.Exists(resourceCacheDescriptionUri.LocalPath))

                    resourceStream.CacheResource(resourceCacheDescriptionUri.LocalPath);
            }
        }

        public static Uri GetCachePathUri(this Uri resourceCacheUri, Uri resourceCacheDirectoryUri)
        {
            // Check for windows drive letter

            if (resourceCacheUri.IsFile)
            {
                if (resourceCacheUri.Segments.Length > 1 && resourceCacheUri.Segments[0] == "/")
                {
                    Match result = Regex.Match(resourceCacheUri.Segments[1], @"^([a-zA-Z]):\/$");

                    if (result.Success)
                    {
                        String cachePath = resourceCacheUri.Scheme + "/" + result.Groups[1] + "/" + String.Join("/", resourceCacheUri.Segments.Skip(2).Select(s => s.TrimEnd('/')));

                        return new Uri(resourceCacheDirectoryUri, cachePath);
                    }
                }
            }

            return new Uri(resourceCacheDirectoryUri, resourceCacheUri.Scheme + "/" + resourceCacheUri.Host + resourceCacheUri.LocalPath);
        }

        public static string GetUrlFromCachePath(String resourceCachePath, string resourceCachedirectory)
        {
            String resourcePathInCache = resourceCachePath.Substring(resourceCachedirectory.Length);

            String[] s = resourcePathInCache.Split(Path.DirectorySeparatorChar);

            if (s.Length > 0)
            {
                string normalizedScheme;
                char directorySeparatorChar;

                if (TransportProtocolSchemes.IsDirectoryProtocolScheme(s[0], out normalizedScheme, out directorySeparatorChar))
                {
                    // Check for windows drive letter

                    if (TransportProtocolSchemes.IsFileProtocolScheme(normalizedScheme) && s.Length > 1)
                    {
                        Match result = Regex.Match(s[1], @"^[a-zA-Z]$");

                        if (result.Success)
                        {
                            return normalizedScheme + s[1] + ":\\" + String.Join(directorySeparatorChar.ToString(), s.Skip(2));
                        }
                    }

                    return normalizedScheme + String.Join(directorySeparatorChar.ToString(), s.Skip(1));
                }
            }

            return resourcePathInCache;
        }

        public static void CacheResource(this Stream stream, String cachePath, Encoding encoding = null)
        {
            if (encoding == null)

                encoding = Encoding.Default;

            Directory.CreateDirectory(Directory.GetParent(cachePath).FullName);

            stream.Seek(0, SeekOrigin.Begin);

            char[] buffer = new char[2048];

            using (StreamReader reader = new StreamReader(stream, encoding, true, buffer.Length, true))
            {
                using (StreamWriter sw =
                    new StreamWriter(
                        cachePath,
                        false,
                        encoding)) 
                {
                    while (true)
                    {
                        int readChars = reader.Read(buffer, 0, buffer.Length);

                        if (readChars > 0)

                            sw.Write(buffer, 0, readChars);

                        else

                            break;
                    }
                }

                stream.Seek(0, SeekOrigin.Begin);
            }

            //using (var fileStream = File.Create(cachePath, 4096, FileOptions.SequentialScan))
            //{
            //    stream.Seek(0, SeekOrigin.Begin);

            //    stream.CopyTo(fileStream);
            //}

            //stream.Seek(0, SeekOrigin.Begin);
        }

        public static void RegisterNamspaceUri(this Uri resourceUri, Uri resourceFQNUri, Object resourceData)
        {
            RESOURCE_URI_TO_RESOURCE_FQNURI_MAP.Add(resourceUri.ToAddressUri(), new Tuple<Uri, object>(resourceFQNUri, resourceData));
        }

        public static bool IsResourceRegistered(this Uri resourceUri, out Uri resourceFQNUri, out Object resourceData)
        {
            Uri resourceUriKey = resourceUri.ToAddressUri();

            if (RESOURCE_URI_TO_RESOURCE_FQNURI_MAP.ContainsKey(resourceUriKey))
            {
                Tuple<Uri, Object> resourceTuple = RESOURCE_URI_TO_RESOURCE_FQNURI_MAP[resourceUriKey];

                resourceFQNUri = resourceTuple.Item1;

                resourceData = resourceTuple.Item2;
            }
            else
            {
                resourceFQNUri = null;

                resourceData = null;
            }

            return resourceFQNUri != null;
        }

        public static bool TryReadFirstLine(this Stream resourceStream, out String firstLine, out Encoding detectedEncoding)
        {
            if (resourceStream.CanRead && resourceStream.CanSeek)
            {
                long startPosition = resourceStream.Position;

                resourceStream.Seek(0, SeekOrigin.Begin);

                using (StreamReader r = new StreamReader(resourceStream, Encoding.UTF8, true, 1024, true))
                {
                    firstLine = r.ReadLine();

                    detectedEncoding = r.CurrentEncoding;
                }

                resourceStream.Seek(startPosition, SeekOrigin.Begin);

                return true;
            }

            firstLine = null;

            detectedEncoding = Encoding.Default;

            return false;
        }

        public static bool TryStreamCachedResource(this Uri resourceLocatorUri, Uri resourceCachePathUri, out Stream resourceStream, out String resourceMediaType)
        {
            if (resourceCachePathUri != null)
            {
                Uri resourceCacheDescriptionUri = GetCachePathUri(resourceLocatorUri, resourceCachePathUri);

                if (File.Exists(resourceCacheDescriptionUri.LocalPath))
                {
                    MemoryStream s = new MemoryStream();

                    if (resourceCacheDescriptionUri.IsFile)
                    {
                        using (FileStream stream = File.OpenRead(resourceCacheDescriptionUri.LocalPath))
                        {
                            stream.CopyTo(s);
                        }
                    }
                    else
                    {
                        using (FileStream stream = File.OpenRead(resourceCacheDescriptionUri.AbsolutePath))
                        {
                            stream.CopyTo(s);
                        }
                    }

                    s.Seek(0, SeekOrigin.Begin);

                    resourceStream = s;

                    if (!resourceCacheDescriptionUri.TryGetFileExtension(out String resourceFileExtension) || !MediaTypes.TryGetNormalizedResourceMediaTypeForFileExtension(resourceFileExtension, out resourceMediaType))

                        resourceMediaType = null;

                    return true;
                }
            }

            resourceStream = null;

            resourceMediaType = null;

            return false;
        }
    }
}
