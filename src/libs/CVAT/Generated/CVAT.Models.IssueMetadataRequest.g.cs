
#nullable enable

namespace CVAT
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class IssueMetadataRequest
    {
        /// <summary>
        /// Saved camera or viewport states keyed by view ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("views")]
        public global::System.Collections.Generic.Dictionary<string, global::CVAT.IssueViewRequest>? Views { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="IssueMetadataRequest" /> class.
        /// </summary>
        /// <param name="views">
        /// Saved camera or viewport states keyed by view ID.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public IssueMetadataRequest(
            global::System.Collections.Generic.Dictionary<string, global::CVAT.IssueViewRequest>? views)
        {
            this.Views = views;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IssueMetadataRequest" /> class.
        /// </summary>
        public IssueMetadataRequest()
        {
        }

    }
}