
using SumeroAkkadian.CuneiformGenerator.Domain.Utilities;

namespace SumeroAkkadian.CuneiformGenerator.Domain.Transliterators
{
    internal class SyllableProcessor
    {
        internal static IEnumerable<string> GetSyllables(string text)
        {
            var rectifiedSyllables = SyllableHelper.EnsureVowelInSyllable(text);

            var syllables = SyllableBreaker.BreakIntoSyllables(rectifiedSyllables);

            return syllables;
        }
    }
}