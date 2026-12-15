
#nullable enable

namespace CVAT
{
    /// <summary>
    /// * `2d-image-v1` - 2D image v1
    /// </summary>
    public enum Issue2DViewFormatEnum
    {
        /// <summary>
        ///
        /// </summary>
        x2dImageV1,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class Issue2DViewFormatEnumExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this Issue2DViewFormatEnum value)
        {
            return value switch
            {
                Issue2DViewFormatEnum.x2dImageV1 => "2d-image-v1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static Issue2DViewFormatEnum? ToEnum(string value)
        {
            return value switch
            {
                "2d-image-v1" => Issue2DViewFormatEnum.x2dImageV1,
                _ => null,
            };
        }
    }
}