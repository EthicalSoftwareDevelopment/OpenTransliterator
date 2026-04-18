using System.ComponentModel;
using System.Reflection;

namespace ArchaicLinguistics.TheTransliterator.Domain.Utilities;

public static class EnumHelper
{
    public static List<EnumDescriptionItem> GetEnumDescriptions<T>() where T : Enum
    {
        return Enum.GetValues(typeof(T))
            .Cast<T>()
            .Select(e => new EnumDescriptionItem
            {
                Description = typeof(T).GetField(e.ToString())
                    .GetCustomAttribute<DescriptionAttribute>()?.Description ?? e.ToString(),
                Value = e
            })
            .ToList();
    }
}
