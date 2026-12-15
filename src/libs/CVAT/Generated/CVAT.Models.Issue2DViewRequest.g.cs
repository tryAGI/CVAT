
#nullable enable

namespace CVAT
{
    /// <summary>
    /// Image viewport state saved when a 2D issue is created.
    /// </summary>
    public sealed partial class Issue2DViewRequest
    {
        /// <summary>
        /// * `2d-image-v1` - 2D image v1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::CVAT.JsonConverters.Issue2DViewFormatEnumJsonConverter))]
        public global::CVAT.Issue2DViewFormatEnum Format { get; set; }

        /// <summary>
        /// Viewport center in unrotated image pixel coordinates.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("center")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<double> Center { get; set; }

        /// <summary>
        /// Canvas pixels per image pixel.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scale")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Scale { get; set; }

        /// <summary>
        /// Clockwise image rotation in degrees.<br/>
        /// * `0` - 0<br/>
        /// * `90` - 90<br/>
        /// * `180` - 180<br/>
        /// * `270` - 270
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rotation")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Rotation { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Issue2DViewRequest" /> class.
        /// </summary>
        /// <param name="center">
        /// Viewport center in unrotated image pixel coordinates.
        /// </param>
        /// <param name="scale">
        /// Canvas pixels per image pixel.
        /// </param>
        /// <param name="rotation">
        /// Clockwise image rotation in degrees.<br/>
        /// * `0` - 0<br/>
        /// * `90` - 90<br/>
        /// * `180` - 180<br/>
        /// * `270` - 270
        /// </param>
        /// <param name="format">
        /// * `2d-image-v1` - 2D image v1
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Issue2DViewRequest(
            global::System.Collections.Generic.IList<double> center,
            double scale,
            int rotation,
            global::CVAT.Issue2DViewFormatEnum format)
        {
            this.Format = format;
            this.Center = center ?? throw new global::System.ArgumentNullException(nameof(center));
            this.Scale = scale;
            this.Rotation = rotation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Issue2DViewRequest" /> class.
        /// </summary>
        public Issue2DViewRequest()
        {
        }

    }
}