
#nullable enable

namespace CVAT
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class IssueWriteRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("frame")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Frame { get; set; }

        /// <summary>
        /// For a 2D point, use [x, y] in image pixels. For a 2D region, use a flat list of image pixel coordinates [x1, y1, x2, y2, ...]. For 3D issues, use [x, y, z] for a point or the 16-value CVAT cuboid format. The first nine cuboid values define its center, Euler rotation, and dimensions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("position")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<double> Position { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::CVAT.IssueMetadataRequest? Metadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("job")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Job { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assignee")]
        public int? Assignee { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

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
        /// Initializes a new instance of the <see cref="IssueWriteRequest" /> class.
        /// </summary>
        /// <param name="frame"></param>
        /// <param name="position">
        /// For a 2D point, use [x, y] in image pixels. For a 2D region, use a flat list of image pixel coordinates [x1, y1, x2, y2, ...]. For 3D issues, use [x, y, z] for a point or the 16-value CVAT cuboid format. The first nine cuboid values define its center, Euler rotation, and dimensions.
        /// </param>
        /// <param name="job"></param>
        /// <param name="message"></param>
        /// <param name="metadata"></param>
        /// <param name="assignee"></param>
        /// <param name="resolved"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public IssueWriteRequest(
            int frame,
            global::System.Collections.Generic.IList<double> position,
            int job,
            string message,
            global::CVAT.IssueMetadataRequest? metadata,
            int? assignee,
            bool? resolved)
        {
            this.Frame = frame;
            this.Position = position ?? throw new global::System.ArgumentNullException(nameof(position));
            this.Metadata = metadata;
            this.Job = job;
            this.Assignee = assignee;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Resolved = resolved;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IssueWriteRequest" /> class.
        /// </summary>
        public IssueWriteRequest()
        {
        }

    }
}