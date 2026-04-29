using System.Collections.Generic;
using System.Linq;
using ArchaicLinguistics.TheTransliterator.Domain.Transliterators.StrategyPatterns;
using Xunit;

namespace ArchaicLinguistics.TheTransliterator.Tests.Transliterators
{
    public class GeezTransliteratorTests
    {
        [Fact]
        public void ConvertToUnicode_Aliases_DoNotThrow_AndMapToExpectedGlyphs()
        {
            var strategy = new GeezTransliterationStrategy();

            var actual = strategy.TransliterateFromLatinEnglishToUnicode("howa").ToList();
            var expected = new List<string> { "\u1206", "\u1206" };

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void ConvertFromUnicodeToLatinEnglish_UsesCanonicalGeezForms()
        {
            var strategy = new GeezTransliterationStrategy();

            var actual = strategy.TransliterateFromUnicodeToLatinEnglish("\u1206\u12F3").ToList();
            var expected = new List<string> { "o", "da" };

            Assert.Equal(expected, actual);
        }
    }
}

