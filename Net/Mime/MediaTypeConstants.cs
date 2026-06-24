using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Net.Mime
{
    public struct MediaTypeConstants
    {
        public const string CONTENT_TYPE_ATTRIBUTE_NAME = "contentType";

        // https://www.iana.org/assignments/media-types/media-types.xhtml
        //ToDo : see https://swagger.io/specification/v2/#mimeTypes for more ...

        public const string ANY_MEDIA_TYPE = "*/*";
        public const string APPLICATION_FORM_URLENCODED = "application/x-www-form-urlencoded";
        public const string MULTIPART_FORMDATA = "multipart/form-data";
        public const string APPLICATION_OCTET_STREAM_MEDIA_TYPE = "application/octet-stream";
        public const string APPLICATION_RSS_PLUS_XML_MEDIA_TYPE = "application/rss+xml";
        public const string TEXT_JSON_MEDIA_TYPE = "text/json";
        public const string TEXT_JAVASCRIPT_MEDIA_TYPE = "text/javascript";
        public const string APPLICATION_SCHEMA_PLUS_JSON_MEDIA_TYPE = "application/schema+json";
        public const string APPLICATION_JSON_MEDIA_TYPE = "application/json";
        public const string TEXT_XML_MEDIA_TYPE = "text/xml";
        public const string APPLICATION_XML_MEDIA_TYPE = "application/xml";
        public const string APPLICATION_SCHEMA_PLUS_XML_MEDIA_TYPE = "application/schema+xml";
        public const string APPLICATION_ATOM_PLUS_XML_MEDIA_TYPE = "application/atom+xml";
        public const string APPLICATION_SOAP_PLUS_XML_MEDIA_TYPE = "application/soap+xml";
        public const string APPLICATION_SOAP_PLUS_BINARY_MEDIA_TYPE = "application/soap+msbin1";
        public const string APPLICATION_SOAP_PLUS_BINARY_PLUS_GZIP_MEDIA_TYPE = "application/soap+msbin1+gzip";
        public const string APPLICATION_SOAP_PLUS_BINARY_PLUS_DEFLATE_MEDIA_TYPE = "application/soap+msbin1+deflate";
        public const string TEXT_HTML_MEDIA_TYPE = "text/html";
        public const string APPLICATION_XHTML_PLUS_XML_MEDIA_TYPE = "application/xhtml+xml";
        public const string TEXT_X_YAML_MEDIA_TYPE = "text/x-yaml";
        public const string TEXT_YAML_CONTENT_TYPE = "text/yaml";
        public const string APPLICATION_X_HYPHEN_YAML_MEDIA_TYPE = "application/x-yaml";
        public const string APPLICATION_YAML_MEDIA_TYPE = "application/yaml";
        public const string APPLICATION_RAML_PLUS_YAML_MEDIA_TYPE = "application/raml+yaml";
        public const string TEXT_MARKDOWN_MEDIA_TYPE = "text/markdown";
        public const string TEXT_MARKDOWN_VARIANT_GFM = "; variant=GFM";
        public const string TEXT_PLAIN_MEDIA_TYPE = "text/plain";
        public const string YML_EXTENSION = ".yml";
        public const string YAML_EXTENSION = ".yaml";
        public const string RAML_EXTENSION = ".raml";
        public const string JSON_EXTENSION = ".json";
        public const string XML_EXTENSION = ".xml";
        public const string XML_SCHEMA_EXTENSION = ".xsd";
        public const string TXT_EXTENSION = ".txt";
    }
}
