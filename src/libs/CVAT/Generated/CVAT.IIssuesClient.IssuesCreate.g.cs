#nullable enable

namespace CVAT
{
    public partial interface IIssuesClient
    {
        /// <summary>
        /// Create an issue
        /// </summary>
        /// <param name="xOrganization"></param>
        /// <param name="org"></param>
        /// <param name="orgId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CVAT.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::CVAT.IssueRead> IssuesCreateAsync(

            global::CVAT.IssueWriteRequest request,
            string? xOrganization = default,
            string? org = default,
            int? orgId = default,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create an issue
        /// </summary>
        /// <param name="xOrganization"></param>
        /// <param name="org"></param>
        /// <param name="orgId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CVAT.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::CVAT.AutoSDKHttpResponse<global::CVAT.IssueRead>> IssuesCreateAsResponseAsync(

            global::CVAT.IssueWriteRequest request,
            string? xOrganization = default,
            string? org = default,
            int? orgId = default,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create an issue
        /// </summary>
        /// <param name="xOrganization"></param>
        /// <param name="org"></param>
        /// <param name="orgId"></param>
        /// <param name="frame"></param>
        /// <param name="position">
        /// For a 2D point, use [x, y] in image pixels. For a 2D region, use a flat list of image pixel coordinates [x1, y1, x2, y2, ...]. For 3D issues, use [x, y, z] for a point or the 16-value CVAT cuboid format. The first nine cuboid values define its center, Euler rotation, and dimensions.
        /// </param>
        /// <param name="metadata"></param>
        /// <param name="job"></param>
        /// <param name="assignee"></param>
        /// <param name="message"></param>
        /// <param name="resolved"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::CVAT.IssueRead> IssuesCreateAsync(
            int frame,
            global::System.Collections.Generic.IList<double> position,
            int job,
            string message,
            string? xOrganization = default,
            string? org = default,
            int? orgId = default,
            global::CVAT.IssueMetadataRequest? metadata = default,
            int? assignee = default,
            bool? resolved = default,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}