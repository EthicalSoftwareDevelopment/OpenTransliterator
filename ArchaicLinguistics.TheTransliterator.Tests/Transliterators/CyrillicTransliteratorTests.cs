using System.Collections.Generic;
using Xunit;
using ArchaicLinguistics.TheTransliterator.Domain.Transliterators;

namespace ArchaicLinguistics.TheTransliterator.Tests.Transliterators
{
    public class CyrillicTransliteratorTests
    {
        [Fact]
        public void ConvertFromUnicodeToLatinEnglish_Basic()
        {
            // Cyrillic: а (a), б (b), в (v)
            string unicode = "\u0430\u0431\u0432";
            var expected = new List<string> { "a", "b", "v" };
            var actual = CyrillicTransliterator.TransliterateFromUnicodeToLatinEnglish(unicode);
            Assert.Equal(expected, actual);
        }
    }
}

