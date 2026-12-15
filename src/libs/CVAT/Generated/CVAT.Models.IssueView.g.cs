#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace CVAT
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct IssueView : global::System.IEquatable<IssueView>
    {
        /// <summary>
        ///
        /// </summary>
        public global::CVAT.IssueViewDiscriminatorFormat? Format { get; }

        /// <summary>
        /// Saved Perspective camera state for a 3D issue.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::CVAT.Issue3DView? X3dPerspectiveV1 { get; init; }
#else
        public global::CVAT.Issue3DView? X3dPerspectiveV1 { get; }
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
            out global::CVAT.Issue3DView? value)
        {
            value = X3dPerspectiveV1;
            return IsX3dPerspectiveV1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::CVAT.Issue3DView PickX3dPerspectiveV1() => X3dPerspectiveV1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'X3dPerspectiveV1' but the value was {ToString()}.");

        /// <summary>
        /// Image viewport state saved when a 2D issue is created.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::CVAT.Issue2DView? X2dImageV1 { get; init; }
#else
        public global::CVAT.Issue2DView? X2dImageV1 { get; }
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
            out global::CVAT.Issue2DView? value)
        {
            value = X2dImageV1;
            return IsX2dImageV1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::CVAT.Issue2DView PickX2dImageV1() => X2dImageV1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'X2dImageV1' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator IssueView(global::CVAT.Issue3DView value) => new IssueView((global::CVAT.Issue3DView?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::CVAT.Issue3DView?(IssueView @this) => @this.X3dPerspectiveV1;

        /// <summary>
        ///
        /// </summary>
        public IssueView(global::CVAT.Issue3DView? value)
        {
            X3dPerspectiveV1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static IssueView FromX3dPerspectiveV1(global::CVAT.Issue3DView? value) => new IssueView(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator IssueView(global::CVAT.Issue2DView value) => new IssueView((global::CVAT.Issue2DView?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::CVAT.Issue2DView?(IssueView @this) => @this.X2dImageV1;

        /// <summary>
        ///
        /// </summary>
        public IssueView(global::CVAT.Issue2DView? value)
        {
            X2dImageV1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static IssueView FromX2dImageV1(global::CVAT.Issue2DView? value) => new IssueView(value);

        /// <summary>
        ///
        /// </summary>
        public IssueView(
            global::CVAT.IssueViewDiscriminatorFormat? format,
            global::CVAT.Issue3DView? x3dPerspectiveV1,
            global::CVAT.Issue2DView? x2dImageV1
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
            global::System.Func<global::CVAT.Issue3DView, TResult>? x3dPerspectiveV1 = null,
            global::System.Func<global::CVAT.Issue2DView, TResult>? x2dImageV1 = null,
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
            global::System.Action<global::CVAT.Issue3DView>? x3dPerspectiveV1 = null,

            global::System.Action<global::CVAT.Issue2DView>? x2dImageV1 = null,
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
            global::System.Action<global::CVAT.Issue3DView>? x3dPerspectiveV1 = null,
            global::System.Action<global::CVAT.Issue2DView>? x2dImageV1 = null,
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
                typeof(global::CVAT.Issue3DView),
                X2dImageV1,
                typeof(global::CVAT.Issue2DView),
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
        public bool Equals(IssueView other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::CVAT.Issue3DView?>.Default.Equals(X3dPerspectiveV1, other.X3dPerspectiveV1) &&
                global::System.Collections.Generic.EqualityComparer<global::CVAT.Issue2DView?>.Default.Equals(X2dImageV1, other.X2dImageV1)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(IssueView obj1, IssueView obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<IssueView>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(IssueView obj1, IssueView obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is IssueView o && Equals(o);
        }
    }
}
