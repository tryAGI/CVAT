
#nullable enable

namespace CVAT
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AnnouncementPreview
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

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
        /// * `hugo` - Hugo<br/>
        /// * `external` - External
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::CVAT.JsonConverters.AnnouncementSourceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::CVAT.AnnouncementSource Source { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_url")]
        public string? ImageUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_url")]
        public string? VideoUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image_alt")]
        public string? ImageAlt { get; set; }

        /// <summary>
        /// Call-to-action button label for opening the announcement URL.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cta")]
        public string? Cta { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnouncementPreview" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="title"></param>
        /// <param name="description"></param>
        /// <param name="publishedAt"></param>
        /// <param name="announce"></param>
        /// <param name="editions"></param>
        /// <param name="url"></param>
        /// <param name="source">
        /// * `hugo` - Hugo<br/>
        /// * `external` - External
        /// </param>
        /// <param name="imageUrl"></param>
        /// <param name="videoUrl"></param>
        /// <param name="imageAlt"></param>
        /// <param name="cta">
        /// Call-to-action button label for opening the announcement URL.
        /// </param>
        /// <param name="label"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnnouncementPreview(
            string id,
            string title,
            string description,
            global::System.DateTime publishedAt,
            bool announce,
            global::System.Collections.Generic.IList<string> editions,
            string url,
            global::CVAT.AnnouncementSource source,
            string? imageUrl,
            string? videoUrl,
            string? imageAlt,
            string? cta,
            string? label)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Title = title ?? throw new global::System.ArgumentNullException(nameof(title));
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.PublishedAt = publishedAt;
            this.Announce = announce;
            this.Editions = editions ?? throw new global::System.ArgumentNullException(nameof(editions));
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.Source = source;
            this.ImageUrl = imageUrl;
            this.VideoUrl = videoUrl;
            this.ImageAlt = imageAlt;
            this.Cta = cta;
            this.Label = label;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnouncementPreview" /> class.
        /// </summary>
        public AnnouncementPreview()
        {
        }

    }
}