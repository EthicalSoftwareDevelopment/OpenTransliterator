using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SumeroAkkadian.CuneiformGenerator.Domain.Transliterators
{
    public class SyllableBreaker
    {
        private static readonly char[] Vowels = { 'a', 'e', 'i', 'o', 'u' };

        public static List<string> BreakIntoSyllables(string text)
        {
            var syllables = new List<string>();
            for (int i = 0; i < text.Length; i++)
            {
                if (i == text.Length - 1) // last character
                {
                    if (Array.IndexOf(Vowels, text[i]) != -1)
                    {
                        syllables.Add(text.Substring(i - 1, 2));
                    }
                    else
                    {
                        syllables.Add("a" + text[i]);
                    }
                    break;
                }
                syllables.Add(text.Substring(i, 2));
                i++;
            }
            return syllables;
        }
    }
}
