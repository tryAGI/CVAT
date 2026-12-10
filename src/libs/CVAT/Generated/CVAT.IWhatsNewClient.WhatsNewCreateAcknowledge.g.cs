#nullable enable

namespace CVAT
{
    public partial interface IWhatsNewClient
    {
        /// <summary>
        /// Acknowledge displayed updates for the current user
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CVAT.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::CVAT.UpdatesState> WhatsNewCreateAcknowledgeAsync(

            global::CVAT.UpdatesAcknowledgementRequest request,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Acknowledge displayed updates for the current user
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CVAT.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::CVAT.AutoSDKHttpResponse<global::CVAT.UpdatesState>> WhatsNewCreateAcknowledgeAsResponseAsync(

            global::CVAT.UpdatesAcknowledgementRequest request,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Acknowledge displayed updates for the current user
        /// </summary>
        /// <param name="releaseVersion"></param>
        /// <param name="announcementsSeenAt"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::CVAT.UpdatesState> WhatsNewCreateAcknowledgeAsync(
            string? releaseVersion = default,
            global::System.DateTime? announcementsSeenAt = default,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}