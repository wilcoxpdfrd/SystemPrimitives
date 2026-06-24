using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace System.Globalization
{
    public static class GlobalizationExtensions
    {
        /// <summary>
        /// Creates a <see cref="CultureInfo"/> that represents the specific culture that is associated with the specified <paramref name="language"/>.
        /// Returns the invariant culture if <paramref name="language"/> is null or empty.
        /// </summary>
        /// <param name="language"></param>
        /// <exception cref="CultureNotFoundException">
        /// <paramref name="language"/> specifies a culture that is not supported.
        /// </exception>
        /// <returns></returns>
        public static CultureInfo ToCulture(this string language)
        {
            if (String.IsNullOrWhiteSpace(language))

                return CultureInfo.InvariantCulture;

            return CultureInfo.CreateSpecificCulture(language);
        }
    }
}
