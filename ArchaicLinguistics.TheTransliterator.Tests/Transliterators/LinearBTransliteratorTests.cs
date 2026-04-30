using System.Collections.Generic;
using Xunit;
using ArchaicLinguistics.TheTransliterator.Domain.Transliterators;

namespace ArchaicLinguistics.TheTransliterator.Tests.Transliterators
{
    public class LinearBTransliteratorTests
    {
        [Fact]
        public void ConvertFromUnicodeToLatinEnglish_Basic()
        {
            // Linear B Syllable B008 A, B010 MA
            string unicode = "\U00010000\U0001000A";
            var expected = new List<string> { "a", "ma" };
            var actual = LinearBTransliterator.TransliterateFromUnicodeToLatinEnglish(unicode);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void ConvertFromUnicodeToLatinEnglish_HandlesMixedSyllableLengths()
        {
            string unicode = "\U00010034\U00010000\U00010039";
            var expected = new List<string> { "wa", "a", "ze" };

            var actual = LinearBTransliterator.TransliterateFromUnicodeToLatinEnglish(unicode);

            Assert.Equal(expected, actual);
        }
    }
}

