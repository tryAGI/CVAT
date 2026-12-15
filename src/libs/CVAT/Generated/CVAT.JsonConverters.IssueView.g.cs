#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace CVAT.JsonConverters
{
    /// <inheritdoc />
    public class IssueViewJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::CVAT.IssueView>
    {
        /// <inheritdoc />
        public override global::CVAT.IssueView Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::CVAT.IssueViewDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::CVAT.IssueViewDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::CVAT.IssueViewDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::CVAT.Issue3DView? x3dPerspectiveV1 = default;
            if (discriminator?.Format == global::CVAT.IssueViewDiscriminatorFormat.x3dPerspectiveV1)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::CVAT.Issue3DView), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::CVAT.Issue3DView> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::CVAT.Issue3DView)}");
                x3dPerspectiveV1 = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::CVAT.Issue2DView? x2dImageV1 = default;
            if (discriminator?.Format == global::CVAT.IssueViewDiscriminatorFormat.x2dImageV1)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::CVAT.Issue2DView), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::CVAT.Issue2DView> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::CVAT.Issue2DView)}");
                x2dImageV1 = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::CVAT.IssueView(
                discriminator?.Format,
                x3dPerspectiveV1,

                x2dImageV1
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::CVAT.IssueView value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsX3dPerspectiveV1)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::CVAT.Issue3DView), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::CVAT.Issue3DView?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::CVAT.Issue3DView).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickX3dPerspectiveV1(), typeInfo);
            }
            else if (value.IsX2dImageV1)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::CVAT.Issue2DView), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::CVAT.Issue2DView?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::CVAT.Issue2DView).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickX2dImageV1(), typeInfo);
            }
        }
    }
}