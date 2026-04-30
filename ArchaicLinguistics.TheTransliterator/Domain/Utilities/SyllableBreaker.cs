using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ArchaicLinguistics.TheTransliterator.Domain.Utilities
{
    public class SyllableBreaker
    {
        public static List<string> BreakIntoSyllables(string text)
        {
            List<string> groups = new List<string>();

            for (int i = 0; i < text.Length; i += 2)
            {
                string group = text.Substring(i, Math.Min(2, text.Length - i));
                groups.Add(group);
            }

            return groups;
        }
        

        public static List<string> BreakIntoSindarinSyllables(string text, List<string> availableSyllables)
        {
            List<string> groups = new List<string>();

            for (int i = 0; i < text.Length; i++)
            {
                var substr = string.Empty;

                // Check for 2-character matches
                if (i < text.Length - 1)
                {
                     substr = text.Substring(i, 2);
                    if (availableSyllables.Contains(substr))
                    {
                        groups.Add(substr);
                        i++; // Skip the next character
                        continue;
                    }
                }

                // Check for 1-character matches
                substr = text.Substring(i, 1);
                if (availableSyllables.Contains(substr))
                {
                    groups.Add(substr);
                }
            }

            return groups;
        }
    }
}
