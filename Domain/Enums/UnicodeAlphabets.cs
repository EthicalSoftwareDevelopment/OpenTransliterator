using System.ComponentModel;

namespace ArchaicLinguistics.TheTransliterator.Domain.Enums;

public enum UnicodeAlphabets
{
    [Description("Please Select")]
    DefaultSelected,
    [Description("English")]
    English,
    [Description("Babylonian & Akkadian Cuneiform")]
    BabylonianAkkadianCuneiform,
    [Description("Cyrillic")]
    Cyrillic,
    [Description("Greek")]
    Greek, 
    [Description("Geez")]
    Geez,
    [Description("Kana")]
    Kana,
    [Description("Phoenician")]
    Phoenician,
    [Description("LinearB")]
    LinearB
}