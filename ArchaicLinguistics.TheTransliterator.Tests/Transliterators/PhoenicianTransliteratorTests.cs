using System.Collections.Generic;
using Xunit;
using ArchaicLinguistics.TheTransliterator.Domain.Transliterators;

namespace ArchaicLinguistics.TheTransliterator.Tests.Transliterators
{
    public class PhoenicianTransliteratorTests
    {
        [Fact]
        public void ConvertFromUnicodeToLatinEnglish_Basic()
        {
            // Aleph, Beth, Shin (Phoenician)
            string unicode = "\U00010900\U00010901\U00010914";
            var expected = new List<string> { "a", "b", "sh" };
            var actual = PhoenicianTransliterator.TransliterateFromUnicodeToLatinEnglish(unicode);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void ConvertToUnicode_Aliases_MapToSamePhoenicianGlyphs()
        {
            var expected = new List<string> { "\U00010905", "\U00010905", "\U00010909", "\U00010909", "\U00010909" };
            var actual = PhoenicianTransliterator.TransliterateToUnicode("uwijy");

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void ConvertFromUnicodeToLatinEnglish_UsesCanonicalReverseForms_ForAliases()
        {
            string unicode = "\U00010905\U00010909\U00010911";
            var expected = new List<string> { "w", "y", "ts" };

            var actual = PhoenicianTransliterator.TransliterateFromUnicodeToLatinEnglish(unicode);

            Assert.Equal(expected, actual);
        }
    }
}

