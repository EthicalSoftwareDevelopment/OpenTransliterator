using System.Collections.Generic;

namespace ArchaicLinguistics.TheTransliterator.Domain.Languages.LinearB;

public class LinearB2LetterDictionary
{
    private static readonly LinearB2LetterDictionary Instance = new LinearB2LetterDictionary();
    public static LinearB2LetterDictionary InstanceAccessor => Instance;
    public readonly Dictionary<string, string> UnicodeMap;

    private LinearB2LetterDictionary()
    {
        UnicodeMap = new Dictionary<string, string>
        {
            {"da", "\U00010023"}, // Linear B Syllable B002 DA
            {"de", "\U00010024"}, // Linear B Syllable B046 DE
            {"di", "\U00010025"}, // Linear B Syllable B036 DI
            {"do", "\U00010026"}, // Linear B Syllable B050 DO
            {"du", "\U00010027"}, // Linear B Syllable B032 DU
            {"ja", "\U00010028"}, // Linear B Syllable B018 JA
            {"je", "\U00010029"}, // Linear B Syllable B026 JE
            {"jo", "\U0001002A"}, // Linear B Syllable B034 JO
            {"ka", "\U00010005"}, // Linear B Syllable B006 KA
            {"ke", "\U00010006"}, // Linear B Syllable B026 KE
            {"ki", "\U00010007"}, // Linear B Syllable B016 KI
            {"ko", "\U00010008"}, // Linear B Syllable B034 KO
            {"ku", "\U00010009"}, // Linear B Syllable B030 KU
            {"ma", "\U0001000A"}, // Linear B Syllable B010 MA
            {"me", "\U0001000B"}, // Linear B Syllable B030 ME
            {"mi", "\U0001000C"}, // Linear B Syllable B020 MI
            {"mo", "\U0001000D"}, // Linear B Syllable B040 MO
            {"mu", "\U0001000E"}, // Linear B Syllable B024 MU
            {"na", "\U0001000F"}, // Linear B Syllable B012 NA
            {"ne", "\U00010010"}, // Linear B Syllable B042 NE
            {"ni", "\U00010011"}, // Linear B Syllable B022 NI
            {"no", "\U00010012"}, // Linear B Syllable B044 NO
            {"nu", "\U00010013"}, // Linear B Syllable B026 NU
            {"pa", "\U0001002B"}, // Linear B Syllable B006 PA
            {"pe", "\U0001002C"}, // Linear B Syllable B026 PE
            {"pi", "\U0001002D"}, // Linear B Syllable B016 PI
            {"po", "\U0001002E"}, // Linear B Syllable B034 PO
            {"pu", "\U0001002F"}, // Linear B Syllable B030 PU
            {"qa", "\U00010030"}, // Linear B Syllable B008 QA
            {"qe", "\U00010031"}, // Linear B Syllable B038 QE
            {"qi", "\U00010032"}, // Linear B Syllable B028 QI
            {"qo", "\U00010033"}, // Linear B Syllable B036 QO
            {"ra", "\U00010014"}, // Linear B Syllable B014 RA
            {"re", "\U00010015"}, // Linear B Syllable B046 RE
            {"ri", "\U00010016"}, // Linear B Syllable B016 RI
            {"ro", "\U00010017"}, // Linear B Syllable B048 RO
            {"ru", "\U00010018"}, // Linear B Syllable B028 RU
            {"sa", "\U00010019"}, // Linear B Syllable B018 SA
            {"se", "\U0001001A"}, // Linear B Syllable B050 SE
            {"si", "\U0001001B"}, // Linear B Syllable B020 SI
            {"so", "\U0001001C"}, // Linear B Syllable B052 SO
            {"su", "\U0001001D"}, // Linear B Syllable B032 SU
            {"ta", "\U0001001E"}, // Linear B Syllable B020 TA
            {"te", "\U0001001F"}, // Linear B Syllable B054 TE
            {"ti", "\U00010020"}, // Linear B Syllable B022 TI
            {"to", "\U00010021"}, // Linear B Syllable B056 TO
            {"tu", "\U00010022"}, // Linear B Syllable B034 TU
            {"wa", "\U00010034"}, // Linear B Syllable B008 WA
            {"we", "\U00010035"}, // Linear B Syllable B038 WE
            {"wi", "\U00010036"}, // Linear B Syllable B028 WI
            {"wo", "\U00010037"}, // Linear B Syllable B036 WO
            {"za", "\U00010038"}, // Linear B Syllable B008 ZA
            {"ze", "\U00010039"}, // Linear B Syllable B038 ZE
            {"zo", "\U0001003A"}  // Linear B Syllable B036 ZO
        };
    }

    public bool TryGetValue(Dictionary<string,string> unicodeMap, string syllable, out string unicodeChar)
    {
        if (unicodeMap.TryGetValue(syllable, out var result))
        {
            unicodeChar = result;
            return true;
        }

        unicodeChar = "?";
        return false;
    }
}

