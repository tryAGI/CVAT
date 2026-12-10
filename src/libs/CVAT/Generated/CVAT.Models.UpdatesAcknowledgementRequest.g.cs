
#nullable enable

namespace CVAT
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdatesAcknowledgementRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("release_version")]
        public string? ReleaseVersion { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("announcements_seen_at")]
        public global::System.DateTime? AnnouncementsSeenAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatesAcknowledgementRequest" /> class.
        /// </summary>
        /// <param name="releaseVersion"></param>
        /// <param name="announcementsSeenAt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdatesAcknowledgementRequest(
            string? releaseVersion,
            global::System.DateTime? announcementsSeenAt)
        {
            this.ReleaseVersion = releaseVersion;
            this.AnnouncementsSeenAt = announcementsSeenAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatesAcknowledgementRequest" /> class.
        /// </summary>
        public UpdatesAcknowledgementRequest()
        {
        }

    }
}