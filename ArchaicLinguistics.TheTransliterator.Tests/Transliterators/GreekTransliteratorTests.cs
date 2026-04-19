using System.Collections.Generic;
using Xunit;
using ArchaicLinguistics.TheTransliterator.Domain.Transliterators;

namespace ArchaicLinguistics.TheTransliterator.Tests.Transliterators
{
    public class GreekTransliteratorTests
    {
        [Fact]
        public void ConvertFromUnicodeToLatinEnglish_Basic()
        {
            // Greek: α (a), β (b), γ (g)
            string unicode = "\u03b1\u03b2\u03b3";
            var expected = new List<string> { "a", "b", "g" };
            var actual = GreekTransliterator.TransliterateFromUnicodeToLatinEnglish(unicode);
            Assert.Equal(expected, actual);
        }
    }
}

