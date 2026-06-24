using AllVerge.SystemPrimitives.Reflection;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace System.Net
{
    public static class SystemNetExtensions
    {
        public static bool TryGetHeaderValues(this WebHeaderCollection headers, String headerName, out String[] values)
        {
            values = headers.AllKeys.Contains(headerName) ? headers.GetValues(headerName) : null;

            return values != null;
        }

        public static bool TryGetHeaderValue(this WebHeaderCollection headers, String headerName, out String value)
        {
            value = headers.AllKeys.Contains(headerName) ? headers.Get(headerName) : null;

            return value != null;
        }

        public static bool TryGetHeaderValues(this WebHeaderCollection headers, HttpRequestHeader header, out String[] values)
        {
            try
            {
                string v = headers[header];

                if (v != null)
                {
                    values = v.Split(',');

                    return true;
                }
            }
            catch (InvalidOperationException)
            {
            }

            values = Array.Empty<String>();

            return false;
        }

        public static bool TryGetHeaderValue(this WebHeaderCollection headers, HttpRequestHeader header, out String value)
        {
            try
            {
                value = headers[header];
            }
            catch (InvalidOperationException)
            {
                value = null;
            }

            return value != null;
        }

        public static bool TryGetHeaderValues(this WebHeaderCollection headers, HttpResponseHeader header, out String[] values)
        {
            try
            {
                string v = headers[header];

                if (v != null)
                {
                    values = v.Split(',');

                    return true;
                }
            }
            catch (InvalidOperationException)
            {
            }

            values = Array.Empty<String>();

            return false;
        }

        public static bool TryGetHeaderValue(this WebHeaderCollection headers, HttpResponseHeader header, out String value)
        {
            try
            {
                value = headers[header];
            }
            catch (InvalidOperationException)
            {
                value = null;
            }

            return value != null;
        }
    }
}
