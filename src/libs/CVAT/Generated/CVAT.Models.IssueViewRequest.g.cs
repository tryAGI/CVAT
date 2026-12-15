#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace CVAT
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct IssueViewRequest : global::System.IEquatable<IssueViewRequest>
    {
        /// <summary>
        ///
        /// </summary>
        public global::CVAT.IssueViewRequestDiscriminatorFormat? Format { get; }

        /// <summary>
        /// Saved Perspective camera state for a 3D issue.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::CVAT.Issue3DViewRequest? X3dPerspectiveV1 { get; init; }
#else
        public global::CVAT.Issue3DViewRequest? X3dPerspectiveV1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(X3dPerspectiveV1))]
#endif
        public bool IsX3dPerspectiveV1 => X3dPerspectiveV1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickX3dPerspectiveV1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::CVAT.Issue3DViewRequest? value)
        {
            value = X3dPerspectiveV1;
            return IsX3dPerspectiveV1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::CVAT.Issue3DViewRequest PickX3dPerspectiveV1() => X3dPerspectiveV1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'X3dPerspectiveV1' but the value was {ToString()}.");

        /// <summary>
        /// Image viewport state saved when a 2D issue is created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::CVAT.Issue2DViewRequest? X2dImageV1 { get; init; }
#else
        public global::CVAT.Issue2DViewRequest? X2dImageV1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(X2dImageV1))]
#endif
        public bool IsX2dImageV1 => X2dImageV1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickX2dImageV1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::CVAT.Issue2DViewRequest? value)
        {
            value = X2dImageV1;
            return IsX2dImageV1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::CVAT.Issue2DViewRequest PickX2dImageV1() => X2dImageV1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'X2dImageV1' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator IssueViewRequest(global::CVAT.Issue3DViewRequest value) => new IssueViewRequest((global::CVAT.Issue3DViewRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::CVAT.Issue3DViewRequest?(IssueViewRequest @this) => @this.X3dPerspectiveV1;

        /// <summary>
        ///
        /// </summary>
        public IssueViewRequest(global::CVAT.Issue3DViewRequest? value)
        {
            X3dPerspectiveV1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static IssueViewRequest FromX3dPerspectiveV1(global::CVAT.Issue3DViewRequest? value) => new IssueViewRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator IssueViewRequest(global::CVAT.Issue2DViewRequest value) => new IssueViewRequest((global::CVAT.Issue2DViewRequest?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::CVAT.Issue2DViewRequest?(IssueViewRequest @this) => @this.X2dImageV1;

        /// <summary>
        ///
        /// </summary>
        public IssueViewRequest(global::CVAT.Issue2DViewRequest? value)
        {
            X2dImageV1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static IssueViewRequest FromX2dImageV1(global::CVAT.Issue2DViewRequest? value) => new IssueViewRequest(value);

        /// <summary>
        ///
        /// </summary>
        public IssueViewRequest(
            global::CVAT.IssueViewRequestDiscriminatorFormat? format,
            global::CVAT.Issue3DViewRequest? x3dPerspectiveV1,
            global::CVAT.Issue2DViewRequest? x2dImageV1
            )
        {
            Format = format;

            X3dPerspectiveV1 = x3dPerspectiveV1;
            X2dImageV1 = x2dImageV1;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            X2dImageV1 as object ??
            X3dPerspectiveV1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            X3dPerspectiveV1?.ToString() ??
            X2dImageV1?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsX3dPerspectiveV1 && !IsX2dImageV1 || !IsX3dPerspectiveV1 && IsX2dImageV1;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::CVAT.Issue3DViewRequest, TResult>? x3dPerspectiveV1 = null,
            global::System.Func<global::CVAT.Issue2DViewRequest, TResult>? x2dImageV1 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (X3dPerspectiveV1 is { } __value0 && x3dPerspectiveV1 != null)
            {
                return x3dPerspectiveV1(__value0);
            }
            else if (X2dImageV1 is { } __value1 && x2dImageV1 != null)
            {
                return x2dImageV1(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::CVAT.Issue3DViewRequest>? x3dPerspectiveV1 = null,

            global::System.Action<global::CVAT.Issue2DViewRequest>? x2dImageV1 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (X3dPerspectiveV1 is { } __value0)
            {
                x3dPerspectiveV1?.Invoke(__value0);
            }
            else if (X2dImageV1 is { } __value1)
            {
                x2dImageV1?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::CVAT.Issue3DViewRequest>? x3dPerspectiveV1 = null,
            global::System.Action<global::CVAT.Issue2DViewRequest>? x2dImageV1 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (X3dPerspectiveV1 is { } __value0)
            {
                x3dPerspectiveV1?.Invoke(__value0);
            }
            else if (X2dImageV1 is { } __value1)
            {
                x2dImageV1?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                X3dPerspectiveV1,
                typeof(global::CVAT.Issue3DViewRequest),
                X2dImageV1,
                typeof(global::CVAT.Issue2DViewRequest),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(IssueViewRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::CVAT.Issue3DViewRequest?>.Default.Equals(X3dPerspectiveV1, other.X3dPerspectiveV1) &&
                global::System.Collections.Generic.EqualityComparer<global::CVAT.Issue2DViewRequest?>.Default.Equals(X2dImageV1, other.X2dImageV1)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(IssueViewRequest obj1, IssueViewRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<IssueViewRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(IssueViewRequest obj1, IssueViewRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is IssueViewRequest o && Equals(o);
        }
    }
}
