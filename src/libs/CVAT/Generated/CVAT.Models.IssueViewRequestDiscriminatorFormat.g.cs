
#nullable enable

namespace CVAT
{
    /// <summary>
    ///
    /// </summary>
    public enum IssueViewRequestDiscriminatorFormat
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
    public static class IssueViewRequestDiscriminatorFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this IssueViewRequestDiscriminatorFormat value)
        {
            return value switch
            {
                IssueViewRequestDiscriminatorFormat.x2dImageV1 => "2d-image-v1",
                IssueViewRequestDiscriminatorFormat.x3dPerspectiveV1 => "3d-perspective-v1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static IssueViewRequestDiscriminatorFormat? ToEnum(string value)
        {
            return value switch
            {
                "2d-image-v1" => IssueViewRequestDiscriminatorFormat.x2dImageV1,
                "3d-perspective-v1" => IssueViewRequestDiscriminatorFormat.x3dPerspectiveV1,
                _ => null,
            };
        }
    }
}