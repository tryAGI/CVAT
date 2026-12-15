#nullable enable

namespace CVAT
{
    public partial interface IIssuesClient
    {
        /// <summary>
        /// Update an issue<br/>
        /// Saved views can be updated only for 3D issues. Send metadata.views to add or replace views by ID.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CVAT.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::CVAT.IssueRead> IssuesPartialUpdateAsync(
            int id,

            global::CVAT.PatchedIssueWriteRequest request,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an issue<br/>
        /// Saved views can be updated only for 3D issues. Send metadata.views to add or replace views by ID.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CVAT.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::CVAT.AutoSDKHttpResponse<global::CVAT.IssueRead>> IssuesPartialUpdateAsResponseAsync(
            int id,

            global::CVAT.PatchedIssueWriteRequest request,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an issue<br/>
        /// Saved views can be updated only for 3D issues. Send metadata.views to add or replace views by ID.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="position">
        /// For a 2D point, use [x, y] in image pixels. For a 2D region, use a flat list of image pixel coordinates [x1, y1, x2, y2, ...]. For 3D issues, use [x, y, z] for a point or the 16-value CVAT cuboid format. The first nine cuboid values define its center, Euler rotation, and dimensions.
        /// </param>
        /// <param name="metadata"></param>
        /// <param name="assignee"></param>
        /// <param name="resolved"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::CVAT.IssueRead> IssuesPartialUpdateAsync(
            int id,
            global::System.Collections.Generic.IList<double>? position = default,
            global::CVAT.IssueMetadataRequest? metadata = default,
            int? assignee = default,
            bool? resolved = default,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}