
#nullable enable

namespace CVAT
{
    /// <summary>
    /// Saved Perspective camera state for a 3D issue.
    /// </summary>
    public sealed partial class Issue3DViewRequest
    {
        /// <summary>
        /// * `3d-perspective-v1` - 3D Perspective v1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::CVAT.JsonConverters.Issue3DViewFormatEnumJsonConverter))]
        public global::CVAT.Issue3DViewFormatEnum Format { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("position")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<double> Position { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("target")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<double> Target { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("up")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<double> Up { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("zoom")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Zoom { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Issue3DViewRequest" /> class.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="target"></param>
        /// <param name="up"></param>
        /// <param name="zoom"></param>
        /// <param name="format">
        /// * `3d-perspective-v1` - 3D Perspective v1
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Issue3DViewRequest(
            global::System.Collections.Generic.IList<double> position,
            global::System.Collections.Generic.IList<double> target,
            global::System.Collections.Generic.IList<double> up,
            double zoom,
            global::CVAT.Issue3DViewFormatEnum format)
        {
            this.Format = format;
            this.Position = position ?? throw new global::System.ArgumentNullException(nameof(position));
            this.Target = target ?? throw new global::System.ArgumentNullException(nameof(target));
            this.Up = up ?? throw new global::System.ArgumentNullException(nameof(up));
            this.Zoom = zoom;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Issue3DViewRequest" /> class.
        /// </summary>
        public Issue3DViewRequest()
        {
        }

    }
}