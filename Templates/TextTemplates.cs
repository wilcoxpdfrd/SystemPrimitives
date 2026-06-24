using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AllVerge.SystemPrimitives.Templates
{
    /// <summary>
    /// Text Templates helper class
    /// </summary>
    public class TextTemplates
    {
        /// <summary>
        /// Helper to prepare arguments for class constructors
        /// </summary>
        /// <param name="baseTypes"></param>
        /// <param name="baseFields"></param>
        /// <param name="types"></param>
        /// <param name="fields"></param>
        /// <param name="argsCombos"></param>
        /// <param name="baseFieldsCombos"></param>
        /// <param name="localFieldsCombos"></param>
        public static void ComboConstructor(string[] baseTypes, string[] baseFields, string[] types, string[] fields, out IEnumerable<IEnumerable<KeyValuePair<String, String>>> argsCombos, out IEnumerable<IEnumerable<String>> baseFieldsCombos, out IEnumerable<IEnumerable<String>> localFieldsCombos)
        {
            if (baseTypes.Length != baseFields.Length || types.Length != fields.Length)

                throw new ArgumentException("Unbalanced inputs.");

            List<IEnumerable<KeyValuePair<String, String>>> argsComboList = new List<IEnumerable<KeyValuePair<string, string>>>();
            List<IEnumerable<String>> baseFieldsComboList = new List<IEnumerable<string>>();
            List<IEnumerable<String>> localFieldsComboList = new List<IEnumerable<string>>();

            IEnumerable<int> elements = Enumerable.Range(0, baseTypes.Length + types.Length);

            IEnumerable<IEnumerable<int>> results = Enumerable.Empty<IEnumerable<int>>();

            for (int i = 1; i <= elements.Count(); i++)

                results = results.Union(elements.Combinations(i));

            foreach (IEnumerable<int> result in results)
            {
                //System.Console.WriteLine(String.Join(",", result));

                List<KeyValuePair<String, String>> argsList = new List<KeyValuePair<string, string>>();
                List<String> baseFieldsList = new List<string>();
                List<String> localFieldsList = new List<string>();

                Queue<int> q = new Queue<int>(result);

                foreach (int element in elements)
                {
                    if (q.Count > 0 && element == q.Peek())
                    {
                        if (element < baseTypes.Length)
                        {
                            argsList.Add(
                                new KeyValuePair<String, String>(
                                    baseTypes[element],
                                    baseFields[element]));

                            baseFieldsList.Add(
                                baseFields[element]);
                        }
                        else
                        {
                            argsList.Add(
                                new KeyValuePair<String, String>(
                                    types[element - baseTypes.Length],
                                    fields[element - baseTypes.Length]));

                            localFieldsList.Add(fields[element - baseTypes.Length]);
                        }

                        q.Dequeue();
                    }
                    else
                    {
                        if (baseTypes.Length <= element)
                        {
                            localFieldsList.Add("null");
                        }
                    }
                }

                if (baseFieldsList.Count == 0)

                    baseFieldsList.Add("Fixable.FixOnRead");

                argsComboList.Add(argsList);
                baseFieldsComboList.Add(baseFieldsList);
                localFieldsComboList.Add(localFieldsList);
            }

            argsCombos = argsComboList;
            baseFieldsCombos = baseFieldsComboList;
            localFieldsCombos = localFieldsComboList;
        }
    }

    static class TextTemplatesEX
    {
        public static IEnumerable<IEnumerable<T>> Combinations<T>(this IEnumerable<T> elements, int sample)
        {
            return sample == 0 ? new[] { new T[0] } :
              elements.SelectMany((e, i) =>
                elements.Skip(i + 1).Combinations(sample - 1).Select(c => (new[] { e }).Concat(c)));
        }
    }
}
