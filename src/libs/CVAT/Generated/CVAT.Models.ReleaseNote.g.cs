
#nullable enable

namespace CVAT
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ReleaseNote
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Version { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Title { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("published_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime PublishedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("announce")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Announce { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("editions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Editions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("has_edition_sections")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasEditionSections { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("highlights")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Highlights { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReleaseNote" /> class.
        /// </summary>
        /// <param name="version"></param>
        /// <param name="title"></param>
        /// <param name="description"></param>
        /// <param name="publishedAt"></param>
        /// <param name="announce"></param>
        /// <param name="editions"></param>
        /// <param name="url"></param>
        /// <param name="hasEditionSections"></param>
        /// <param name="highlights"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReleaseNote(
            string version,
            string title,
            string description,
            global::System.DateTime publishedAt,
            bool announce,
            global::System.Collections.Generic.IList<string> editions,
            string url,
            bool hasEditionSections,
            global::System.Collections.Generic.IList<string> highlights)
        {
            this.Version = version ?? throw new global::System.ArgumentNullException(nameof(version));
            this.Title = title ?? throw new global::System.ArgumentNullException(nameof(title));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.PublishedAt = publishedAt;
            this.Announce = announce;
            this.Editions = editions ?? throw new global::System.ArgumentNullException(nameof(editions));
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.HasEditionSections = hasEditionSections;
            this.Highlights = highlights ?? throw new global::System.ArgumentNullException(nameof(highlights));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReleaseNote" /> class.
        /// </summary>
        public ReleaseNote()
        {
        }

    }
}