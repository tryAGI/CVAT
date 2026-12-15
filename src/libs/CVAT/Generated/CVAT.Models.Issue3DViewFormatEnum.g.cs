
#nullable enable

namespace CVAT
{
    /// <summary>
    /// * `3d-perspective-v1` - 3D Perspective v1
    /// </summary>
    public enum Issue3DViewFormatEnum
    {
        /// <summary>
        ///
        /// </summary>
        x3dPerspectiveV1,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class Issue3DViewFormatEnumExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this Issue3DViewFormatEnum value)
        {
            return value switch
            {
                Issue3DViewFormatEnum.x3dPerspectiveV1 => "3d-perspective-v1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static Issue3DViewFormatEnum? ToEnum(string value)
        {
            return value switch
            {
                "3d-perspective-v1" => Issue3DViewFormatEnum.x3dPerspectiveV1,
                _ => null,
            };
        }
    }
}