#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace CVAT.JsonConverters
{
    /// <inheritdoc />
    public class IssueViewRequestJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::CVAT.IssueViewRequest>
    {
        /// <inheritdoc />
        public override global::CVAT.IssueViewRequest Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::CVAT.IssueViewRequestDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::CVAT.IssueViewRequestDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::CVAT.IssueViewRequestDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::CVAT.Issue3DViewRequest? x3dPerspectiveV1 = default;
            if (discriminator?.Format == global::CVAT.IssueViewRequestDiscriminatorFormat.x3dPerspectiveV1)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::CVAT.Issue3DViewRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::CVAT.Issue3DViewRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::CVAT.Issue3DViewRequest)}");
                x3dPerspectiveV1 = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::CVAT.Issue2DViewRequest? x2dImageV1 = default;
            if (discriminator?.Format == global::CVAT.IssueViewRequestDiscriminatorFormat.x2dImageV1)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::CVAT.Issue2DViewRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::CVAT.Issue2DViewRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::CVAT.Issue2DViewRequest)}");
                x2dImageV1 = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::CVAT.IssueViewRequest(
                discriminator?.Format,
                x3dPerspectiveV1,

                x2dImageV1
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::CVAT.IssueViewRequest value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsX3dPerspectiveV1)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::CVAT.Issue3DViewRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::CVAT.Issue3DViewRequest?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::CVAT.Issue3DViewRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickX3dPerspectiveV1(), typeInfo);
            }
            else if (value.IsX2dImageV1)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::CVAT.Issue2DViewRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::CVAT.Issue2DViewRequest?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::CVAT.Issue2DViewRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickX2dImageV1(), typeInfo);
            }
        }
    }
}