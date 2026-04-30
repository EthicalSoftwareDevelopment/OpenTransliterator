using System.ComponentModel;
using System.Reflection;

namespace ArchaicLinguistics.TheTransliterator.Domain.Utilities;

public static class EnumHelper
{
    public static List<EnumDescriptionItem> GetEnumDescriptions<T>() where T : Enum
    {
        return Enum.GetValues(typeof(T))
            .Cast<T>()
            .Select(e =>
            {
                var field = typeof(T).GetField(e.ToString());

                return new EnumDescriptionItem
                {
                    Description = field?.GetCustomAttribute<DescriptionAttribute>()?.Description ?? e.ToString(),
                    Value = e
                };
            })
            .ToList();
    }
}
