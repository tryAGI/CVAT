
#nullable enable

namespace CVAT
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdatesState
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_seen_release_notes_version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string LastSeenReleaseNotesVersion { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_seen_announcements_date")]
        public global::System.DateTime? LastSeenAnnouncementsDate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("promotion_notifications_allowed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool PromotionNotificationsAllowed { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatesState" /> class.
        /// </summary>
        /// <param name="lastSeenReleaseNotesVersion"></param>
        /// <param name="promotionNotificationsAllowed"></param>
        /// <param name="lastSeenAnnouncementsDate"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdatesState(
            string lastSeenReleaseNotesVersion,
            bool promotionNotificationsAllowed,
            global::System.DateTime? lastSeenAnnouncementsDate)
        {
            this.LastSeenReleaseNotesVersion = lastSeenReleaseNotesVersion ?? throw new global::System.ArgumentNullException(nameof(lastSeenReleaseNotesVersion));
            this.LastSeenAnnouncementsDate = lastSeenAnnouncementsDate;
            this.PromotionNotificationsAllowed = promotionNotificationsAllowed;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatesState" /> class.
        /// </summary>
        public UpdatesState()
        {
        }

    }
}