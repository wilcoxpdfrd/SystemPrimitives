using Humanizer;
using Humanizer.Inflections;
using System;
using System.Collections.Generic;
using System.Text;

namespace AllVerge.SystemPrimitives.Humanization
{
    public static class HumanizationExtensions
    {
        /// <summary>
        /// Singularizes the provided input considering irregular words
        /// </summary>
        /// <param name="word">Word to be singularized</param>
        /// <param name="inputIsKnownToBePlural">Normally you call Singularize on plural words; but if you're unsure call it with false</param>
        /// <param name="skipSimpleWords">Skip singularizing single words that have an 's' on the end</param>
        /// <returns></returns>
        public static string Singularize(this string word, bool inputIsKnownToBePlural = false, bool skipSimpleWords = false)
        {
            // ToDo:  Add localization  (when Raml supports non-enUS localizations) - see Humanizer.Configuration
            return word.Singularize(inputIsKnownToBePlural, skipSimpleWords);
        }

        /// <summary>
        /// Pluralizes the provided input considering irregular words
        /// </summary>
        /// <param name="word">Word to be pluralized</param>
        /// <param name="inputIsKnownToBeSingular">Normally you call Pluralize on singular words; but if you're unsure call it with false</param>
        /// <returns></returns>
        public static string Pluralize(this string word, bool inputIsKnownToBeSingular = false)
        {
            // ToDo:  Add localization  (when Raml supports non-enUS localizations) - see Humanizer.Configuration
            return word.Pluralize(inputIsKnownToBeSingular);
        }
    }
}
