namespace SumeroAkkadian.CuneiformGenerator.Domain.Utilities
{
    public class SyllableHelper
    {
        private static readonly char[] Vowels = { 'a', 'e', 'i', 'o', 'u' };

        public static string EnsureVowelInSyllable(string text)
        {
            char lastVowel = '\0';
            string result = "";

            for (int i = 0; i < text.Length; i += 2)
            {
                string syllable = text.Substring(i, Math.Min(2, text.Length - i));

                if (!Array.Exists(Vowels, vowel => syllable.Contains(vowel)))
                {
                    if (lastVowel != '\0')
                    {
                        syllable = lastVowel + syllable;
                    }
                    else
                    {
                        syllable = "a" + syllable;
                    }
                }
                else
                {
                    lastVowel = syllable.Contains('a') ? 'a' : syllable.Contains('e') ? 'e' : syllable.Contains('i') ? 'i' : syllable.Contains('o') ? 'o' : 'u';
                }

                result += syllable;
            }

            return result;
        }
    }
}

