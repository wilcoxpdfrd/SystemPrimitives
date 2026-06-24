using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace AllVerge.SystemPrimitives.Net
{
    public struct TransportProtocolSchemes
    {
        public const string SchemeDelimiter = "://";

        public const String HTTP = "http";
        public const String HTTPS = "https";
        public const String NET_PIPE = "net.pipe";
        public const String NET_TCP = "net.tcp";
        public const String MAIL_TO = "mailto";
        public const String FILE = "file";
        public const String FTP = "ftp";
        public const String GOPHER = "gopher";
        public const String NEWS = "news";
        public const String NNTP = "nntp";
        /// <summary>
        /// An alias for the "tcp" NetMQ protocol
        /// </summary>
        public const String ZEROMQ_TCP = "zeromq.tcp";
        /// <summary>
        /// An alias for the "inproc" NetMQ protocol
        /// </summary>
        public const String ZEROMQ_IPC = "zeromq.ipc";
        ///// <summary>
        ///// An alias for the "ipc" (posix-named pipes) ZeroMQ protocol (not currently supported by NetMQ)
        ///// </summary>
        //public const String ZEROMQ_PNP = "zeromq.pnp";

        public const String HTTP_DELIMITED = HTTP + SchemeDelimiter;
        public const String HTTPS_DELIMITED = HTTPS + SchemeDelimiter;
        public const String NET_PIPE_DELIMITED = NET_PIPE + SchemeDelimiter;
        public const String NET_TCP_DELIMITED = NET_TCP + SchemeDelimiter;
        public const String MAIL_TO_DELIMITED = MAIL_TO + SchemeDelimiter;
        public const String FILE_DELIMITED = FILE + SchemeDelimiter;
        public const String FTP_DELIMITED = FTP + SchemeDelimiter;
        public const String GOPHER_DELIMITED = GOPHER + SchemeDelimiter;
        public const String NEWS_DELIMITED = NEWS + SchemeDelimiter;
        public const String NNTP_DELIMITED = NNTP + SchemeDelimiter;
        public const String ZEROMQ_TCP_DELIMITED = ZEROMQ_TCP + SchemeDelimiter;
        public const String ZEROMQ_IPC_DELIMITED = ZEROMQ_IPC + SchemeDelimiter;

        /// <summary>
        /// Indicates whether <paramref name="scheme"/> is a resource directory protocol scheme (currently only implemented for file, http, and https schemes ...).
        /// </summary>
        /// <param name="scheme"></param>
        /// <param name="normalizedScheme"></param>
        /// <param name="directorySeparatorChar"></param>
        /// <returns></returns>
        public static bool IsDirectoryProtocolScheme(String scheme, out String normalizedScheme, out char directorySeparatorChar)
        {
            scheme = scheme.TrimEnd(":/".ToCharArray()).ToLowerInvariant();

            switch (scheme)
            {
                case HTTP:
                case HTTPS:
                    normalizedScheme = scheme + @"://";
                    directorySeparatorChar = '/';
                    return true;
                case FILE:
                    normalizedScheme = scheme + @"://";
                    directorySeparatorChar = Path.DirectorySeparatorChar;
                    return true;
                default:
                    normalizedScheme = null;
                    directorySeparatorChar = (char)0;
                    return false;
            }
        }

        /// <summary>
        /// Indicates whether <paramref name="scheme"/> is the file protocol scheme.
        /// </summary>
        /// <param name="scheme"></param>
        /// <returns></returns>
        public static bool IsFileProtocolScheme(String scheme)
        {
            scheme = scheme.TrimEnd(":/".ToCharArray()).ToLowerInvariant();

            switch (scheme)
            {
                case FILE:
                    return true;
                default:
                    return false;
            }
        }
    }
}
