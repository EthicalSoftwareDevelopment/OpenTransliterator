namespace ArchaicLinguistics.TheTransliterator.Domain.Languages.Cuneiform
{
    // Accessor/facade class
    public class CuneiformDictionary
    {
        private static readonly CuneiformDictionary Instance = new CuneiformDictionary();
        public static CuneiformDictionary InstanceAccessor => Instance;

        public Cuneiform2LetterDictionary TwoLetter => Cuneiform2LetterDictionary.InstanceAccessor;
        public Cuneiform3LetterDictionary ThreeLetter => Cuneiform3LetterDictionary.InstanceAccessor;

        private CuneiformDictionary() { }
    }
}