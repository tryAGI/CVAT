
#nullable enable

namespace CVAT
{
    /// <summary>
    /// * `hugo` - Hugo<br/>
    /// * `external` - External
    /// </summary>
    public enum AnnouncementSource
    {
        /// <summary>
        ///
        /// </summary>
        External,
        /// <summary>
        ///
        /// </summary>
        Hugo,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AnnouncementSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AnnouncementSource value)
        {
            return value switch
            {
                AnnouncementSource.External => "external",
                AnnouncementSource.Hugo => "hugo",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AnnouncementSource? ToEnum(string value)
        {
            return value switch
            {
                "external" => AnnouncementSource.External,
                "hugo" => AnnouncementSource.Hugo,
                _ => null,
            };
        }
    }
}