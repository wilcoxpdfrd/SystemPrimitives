using System;
using System.Collections.Generic;
using System.Text;

namespace AllVerge.SystemPrimitives.Net.Mime
{
    internal class MediaTypeMap
    {
        public static object LockObj = new object();

        private static Dictionary<string, string> normalizedMediaTypeMap = new Dictionary<string, string>();
        private static Dictionary<string, string> normalizedFileExt2MediaTypeMap = new Dictionary<string, string>();

        /// <summary>
        /// Do not call directly from your code.
        /// </summary>
        /// <param name="resourceMediaType"></param>
        /// <param name="normalizedResourceMediaType"></param>
        internal static void AddMediaTypeMapEntry(string resourceMediaType, string normalizedResourceMediaType)
        {
            if (!normalizedMediaTypeMap.ContainsKey(resourceMediaType))

                normalizedMediaTypeMap.Add(resourceMediaType, normalizedResourceMediaType);

            else

                throw new ArgumentException($"Parameter {resourceMediaType} already exists in dictionary.", nameof(resourceMediaType));
        }

        /// <summary>
        /// Do not call directly from your code.
        /// </summary>
        /// <param name="fileExtension"></param>
        /// <param name="normalizedResourceMediaType"></param>
        internal static void AddFileExtenstionContentTypeMapEntry(string fileExtension, string normalizedResourceMediaType)
        {
            if (!normalizedFileExt2MediaTypeMap.ContainsKey(fileExtension))

                normalizedFileExt2MediaTypeMap.Add(fileExtension, normalizedResourceMediaType);

            else

                throw new ArgumentException($"Parameter {fileExtension} already exists in dictionary.", nameof(fileExtension));
        }

        /// <summary>
        /// Do not call directly from your code.  Use <see cref="MediaTypes.TryGetNormalizedResourceMediaType(string, out string)"/> instead.
        /// </summary>
        /// <param name="resourceMediaType"></param>
        /// <param name="normalizedResourceMediaType"></param>
        /// <returns></returns>
        internal static bool TryGetNormalizedResourceMediaType(string resourceMediaType, out string normalizedResourceMediaType)
        {
            if (resourceMediaType != null)
            {
                if (normalizedMediaTypeMap.ContainsKey(resourceMediaType))
                {
                    normalizedResourceMediaType = normalizedMediaTypeMap[resourceMediaType];

                    return true;
                }
            }

            normalizedResourceMediaType = null;

            return false;
        }

        /// <summary>
        /// Do not call directly from your code.  Use <see cref="MediaTypes.TryGetNormalizedResourceMediaTypeForFileExtension(string, out string)"/> instead.
        /// </summary>
        /// <param name="resourceFileExtension"></param>
        /// <param name="normalizedResourceMediaType"></param>
        /// <returns></returns>
        internal static bool TryGetNormalizedResourceMediaTypeForFileExtension(string resourceFileExtension, out string normalizedResourceMediaType)
        {
            if (normalizedFileExt2MediaTypeMap.ContainsKey(resourceFileExtension))

                normalizedResourceMediaType = normalizedFileExt2MediaTypeMap[resourceFileExtension];

            else

                normalizedResourceMediaType = null;

            return normalizedResourceMediaType != null;
        }

        internal static void ClearMediaTypeMaps()
        {
            normalizedMediaTypeMap.Clear();

            normalizedFileExt2MediaTypeMap.Clear();
        }
    }
}
