using System;
using System.Text;

namespace AllVerge.SystemPrimitives.Net.Mime
{
    public class MediaTypes
    {
        static MediaTypes()
        {
            InitializeMediaTypeMaps();
        }

        /// <summary>
        /// Parses Content-Type
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="mediaTypeVariant"></param>
        /// <param name="contentEncoding"></param>
        /// <returns>media-type</returns>
        public static string ParseMediaType(string contentType, out string mediaTypeVariant, out Encoding contentEncoding)
        {
            if (contentType == null)
            {
                contentEncoding = null;

                mediaTypeVariant = null;

                return null;
            }

            string[] contentTypeSegments = contentType.Split(';');

            contentEncoding = null;

            mediaTypeVariant = null;

            for (int i = 1; i < contentTypeSegments.Length; i++)
            {
                string contentTypeSegment = contentTypeSegments[i].Trim().ToLower();

                string[] contentTypeSegmentParts = contentTypeSegment.Split('=');

                if (contentTypeSegmentParts.Length > 1)
                {
                    switch (contentTypeSegmentParts[0])
                    {
                        case "charset":

                            contentEncoding = Encoding.GetEncoding(contentTypeSegmentParts[1]);

                            break;

                        case "variant":

                            mediaTypeVariant = contentTypeSegmentParts[1];

                            break;

                        default:

                            throw new NotImplementedException(contentTypeSegmentParts[0]);
                    }
                }
                else if (contentTypeSegmentParts.Length > 0)

                    contentEncoding = Encoding.GetEncoding(contentTypeSegmentParts[1]);
            }

            return contentTypeSegments[0].ToLower();
        }

        public static bool TryGetNormalizedResourceMediaType(string resourceMediaType, out string normalizedResourceMediaType)
        {
            return MediaTypeMap.TryGetNormalizedResourceMediaType(resourceMediaType, out normalizedResourceMediaType);
        }

        public static bool TryGetNormalizedResourceMediaTypeForFileExtension(string resourceFileExtension, out string normalizedResourceMediaType)
        {
            return MediaTypeMap.TryGetNormalizedResourceMediaTypeForFileExtension(resourceFileExtension, out normalizedResourceMediaType);
        }

        private static void InitializeMediaTypeMaps()
        {
            lock (MediaTypeMap.LockObj)
            {
                MediaTypeMap.ClearMediaTypeMaps();

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.APPLICATION_FORM_URLENCODED,
                    MediaTypeConstants.APPLICATION_FORM_URLENCODED);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.MULTIPART_FORMDATA,
                    MediaTypeConstants.MULTIPART_FORMDATA);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.APPLICATION_OCTET_STREAM_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_OCTET_STREAM_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.APPLICATION_RSS_PLUS_XML_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_RSS_PLUS_XML_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.TEXT_JSON_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_JSON_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.TEXT_JAVASCRIPT_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_JSON_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.APPLICATION_JSON_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_JSON_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.APPLICATION_SCHEMA_PLUS_JSON_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_SCHEMA_PLUS_JSON_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.TEXT_XML_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_XML_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.APPLICATION_XML_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_XML_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.APPLICATION_SCHEMA_PLUS_XML_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_SCHEMA_PLUS_XML_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.APPLICATION_ATOM_PLUS_XML_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_ATOM_PLUS_XML_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.APPLICATION_SOAP_PLUS_XML_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_SOAP_PLUS_XML_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.APPLICATION_SOAP_PLUS_BINARY_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_SOAP_PLUS_BINARY_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.APPLICATION_SOAP_PLUS_BINARY_PLUS_GZIP_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_SOAP_PLUS_BINARY_PLUS_GZIP_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.APPLICATION_SOAP_PLUS_BINARY_PLUS_DEFLATE_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_SOAP_PLUS_BINARY_PLUS_DEFLATE_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.TEXT_HTML_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_XHTML_PLUS_XML_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.APPLICATION_XHTML_PLUS_XML_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_XHTML_PLUS_XML_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.TEXT_X_YAML_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_YAML_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.TEXT_YAML_CONTENT_TYPE,
                    MediaTypeConstants.APPLICATION_YAML_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.APPLICATION_X_HYPHEN_YAML_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_YAML_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.APPLICATION_YAML_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_YAML_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.APPLICATION_RAML_PLUS_YAML_MEDIA_TYPE,
                    MediaTypeConstants.APPLICATION_RAML_PLUS_YAML_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.TEXT_MARKDOWN_MEDIA_TYPE,
                    MediaTypeConstants.TEXT_MARKDOWN_MEDIA_TYPE);

                MediaTypeMap.AddMediaTypeMapEntry(
                    MediaTypeConstants.TEXT_PLAIN_MEDIA_TYPE,
                    MediaTypeConstants.TEXT_PLAIN_MEDIA_TYPE);

                MediaTypeMap.AddFileExtenstionContentTypeMapEntry(
                    MediaTypeConstants.TXT_EXTENSION,
                    MediaTypeConstants.TEXT_PLAIN_MEDIA_TYPE);

                MediaTypeMap.AddFileExtenstionContentTypeMapEntry(
                    MediaTypeConstants.YML_EXTENSION,
                    MediaTypeConstants.APPLICATION_YAML_MEDIA_TYPE);

                MediaTypeMap.AddFileExtenstionContentTypeMapEntry(
                    MediaTypeConstants.YAML_EXTENSION,
                    MediaTypeConstants.APPLICATION_YAML_MEDIA_TYPE);

                MediaTypeMap.AddFileExtenstionContentTypeMapEntry(
                    MediaTypeConstants.RAML_EXTENSION,
                    MediaTypeConstants.APPLICATION_RAML_PLUS_YAML_MEDIA_TYPE);

                MediaTypeMap.AddFileExtenstionContentTypeMapEntry(
                    MediaTypeConstants.JSON_EXTENSION,
                    MediaTypeConstants.APPLICATION_JSON_MEDIA_TYPE);

                MediaTypeMap.AddFileExtenstionContentTypeMapEntry(
                    MediaTypeConstants.XML_EXTENSION,
                    MediaTypeConstants.APPLICATION_XML_MEDIA_TYPE);

                MediaTypeMap.AddFileExtenstionContentTypeMapEntry(
                    MediaTypeConstants.XML_SCHEMA_EXTENSION,
                    MediaTypeConstants.APPLICATION_SCHEMA_PLUS_XML_MEDIA_TYPE);
            }
        }
    }
}
