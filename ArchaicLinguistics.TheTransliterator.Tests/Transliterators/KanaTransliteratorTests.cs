using System.Collections.Generic;
using Xunit;
using ArchaicLinguistics.TheTransliterator.Domain.Transliterators;

namespace ArchaicLinguistics.TheTransliterator.Tests.Transliterators
{
    public class KanaTransliteratorTests
    {
        [Fact]
        public void ConvertFromUnicodeToLatinEnglish_Basic()
        {
            // Hiragana: あ (a), きゃ (kya), し (shi)
            string unicode = "\u3042\u304d\u3083\u3057";
            var expected = new List<string> { "a", "kya", "shi" };
            var actual = KanaTransliterator.TransliterateFromUnicodeToLatinEnglish(unicode);
            Assert.Equal(expected, actual);
        }
    }
}

