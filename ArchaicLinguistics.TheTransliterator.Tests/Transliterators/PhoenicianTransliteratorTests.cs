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
    }
}

