
#nullable enable

namespace CVAT
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdatesSummary
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("edition")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Edition { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::CVAT.UpdatesState State { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("latest_release")]
        public global::CVAT.ReleaseNote? LatestRelease { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("latest_announced_release")]
        public global::CVAT.ReleaseNote? LatestAnnouncedRelease { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("announcements")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::CVAT.AnnouncementPreview> Announcements { get; set; }

        /// <summary>
        /// Sources that could not be refreshed; their content may be missing or stale.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unavailable_sources")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::CVAT.AnnouncementSource> UnavailableSources { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("release_history_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ReleaseHistoryUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("announcement_history_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AnnouncementHistoryUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updates_history_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UpdatesHistoryUrl { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatesSummary" /> class.
        /// </summary>
        /// <param name="edition"></param>
        /// <param name="state"></param>
        /// <param name="announcements"></param>
        /// <param name="unavailableSources">
        /// Sources that could not be refreshed; their content may be missing or stale.
        /// </param>
        /// <param name="releaseHistoryUrl"></param>
        /// <param name="announcementHistoryUrl"></param>
        /// <param name="updatesHistoryUrl"></param>
        /// <param name="latestRelease"></param>
        /// <param name="latestAnnouncedRelease"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdatesSummary(
            string edition,
            global::CVAT.UpdatesState state,
            global::System.Collections.Generic.IList<global::CVAT.AnnouncementPreview> announcements,
            global::System.Collections.Generic.IList<global::CVAT.AnnouncementSource> unavailableSources,
            string releaseHistoryUrl,
            string announcementHistoryUrl,
            string updatesHistoryUrl,
            global::CVAT.ReleaseNote? latestRelease,
            global::CVAT.ReleaseNote? latestAnnouncedRelease)
        {
            this.Edition = edition ?? throw new global::System.ArgumentNullException(nameof(edition));
            this.State = state ?? throw new global::System.ArgumentNullException(nameof(state));
            this.LatestRelease = latestRelease;
            this.LatestAnnouncedRelease = latestAnnouncedRelease;
            this.Announcements = announcements ?? throw new global::System.ArgumentNullException(nameof(announcements));
            this.UnavailableSources = unavailableSources ?? throw new global::System.ArgumentNullException(nameof(unavailableSources));
            this.ReleaseHistoryUrl = releaseHistoryUrl ?? throw new global::System.ArgumentNullException(nameof(releaseHistoryUrl));
            this.AnnouncementHistoryUrl = announcementHistoryUrl ?? throw new global::System.ArgumentNullException(nameof(announcementHistoryUrl));
            this.UpdatesHistoryUrl = updatesHistoryUrl ?? throw new global::System.ArgumentNullException(nameof(updatesHistoryUrl));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatesSummary" /> class.
        /// </summary>
        public UpdatesSummary()
        {
        }

    }
}