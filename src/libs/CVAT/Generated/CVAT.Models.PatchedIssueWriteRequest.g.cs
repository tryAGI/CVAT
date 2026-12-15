
#nullable enable

namespace CVAT
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PatchedIssueWriteRequest
    {
        /// <summary>
        /// For a 2D point, use [x, y] in image pixels. For a 2D region, use a flat list of image pixel coordinates [x1, y1, x2, y2, ...]. For 3D issues, use [x, y, z] for a point or the 16-value CVAT cuboid format. The first nine cuboid values define its center, Euler rotation, and dimensions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("position")]
        public global::System.Collections.Generic.IList<double>? Position { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::CVAT.IssueMetadataRequest? Metadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assignee")]
        public int? Assignee { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolved")]
        public bool? Resolved { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchedIssueWriteRequest" /> class.
        /// </summary>
        /// <param name="position">
        /// For a 2D point, use [x, y] in image pixels. For a 2D region, use a flat list of image pixel coordinates [x1, y1, x2, y2, ...]. For 3D issues, use [x, y, z] for a point or the 16-value CVAT cuboid format. The first nine cuboid values define its center, Euler rotation, and dimensions.
        /// </param>
        /// <param name="metadata"></param>
        /// <param name="assignee"></param>
        /// <param name="resolved"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchedIssueWriteRequest(
            global::System.Collections.Generic.IList<double>? position,
            global::CVAT.IssueMetadataRequest? metadata,
            int? assignee,
            bool? resolved)
        {
            this.Position = position;
            this.Metadata = metadata;
            this.Assignee = assignee;
            this.Resolved = resolved;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchedIssueWriteRequest" /> class.
        /// </summary>
        public PatchedIssueWriteRequest()
        {
        }

    }
}