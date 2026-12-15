
#nullable enable

namespace CVAT
{
    /// <summary>
    ///
    /// </summary>
    public enum IssueViewDiscriminatorFormat
    {
        /// <summary>
        ///
        /// </summary>
        x2dImageV1,
        /// <summary>
        ///
        /// </summary>
        x3dPerspectiveV1,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class IssueViewDiscriminatorFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this IssueViewDiscriminatorFormat value)
        {
            return value switch
            {
                IssueViewDiscriminatorFormat.x2dImageV1 => "2d-image-v1",
                IssueViewDiscriminatorFormat.x3dPerspectiveV1 => "3d-perspective-v1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static IssueViewDiscriminatorFormat? ToEnum(string value)
        {
            return value switch
            {
                "2d-image-v1" => IssueViewDiscriminatorFormat.x2dImageV1,
                "3d-perspective-v1" => IssueViewDiscriminatorFormat.x3dPerspectiveV1,
                _ => null,
            };
        }
    }
}