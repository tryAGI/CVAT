#nullable enable

namespace CVAT
{
    public partial interface IQualityClient
    {
        /// <summary>
        /// Get a quality report requirement confusion matrix
        /// </summary>
        /// <param name="format">
        /// Default Value: json
        /// </param>
        /// <param name="id"></param>
        /// <param name="requirement"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CVAT.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> QualityRetrieveReportRequirementConfusionAsTextAsync(
            int id,
            int requirement,
            global::CVAT.QualityRetrieveReportRequirementConfusionFormat? format = default,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a quality report requirement confusion matrix
        /// </summary>
        /// <param name="format">
        /// Default Value: json
        /// </param>
        /// <param name="id"></param>
        /// <param name="requirement"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CVAT.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> QualityRetrieveReportRequirementConfusionAsTextAsStreamAsync(
            int id,
            int requirement,
            global::CVAT.QualityRetrieveReportRequirementConfusionFormat? format = default,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a quality report requirement confusion matrix
        /// </summary>
        /// <param name="format">
        /// Default Value: json
        /// </param>
        /// <param name="id"></param>
        /// <param name="requirement"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CVAT.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::CVAT.AutoSDKHttpResponse<global::System.IO.Stream>> QualityRetrieveReportRequirementConfusionAsTextAsStreamAsResponseAsync(
            int id,
            int requirement,
            global::CVAT.QualityRetrieveReportRequirementConfusionFormat? format = default,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a quality report requirement confusion matrix
        /// </summary>
        /// <param name="format">
        /// Default Value: json
        /// </param>
        /// <param name="id"></param>
        /// <param name="requirement"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::CVAT.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> QualityRetrieveReportRequirementConfusionAsTextWriteToAsync(
            int id,
            int requirement,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::CVAT.QualityRetrieveReportRequirementConfusionFormat? format = default,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a quality report requirement confusion matrix
        /// </summary>
        /// <param name="format">
        /// Default Value: json
        /// </param>
        /// <param name="id"></param>
        /// <param name="requirement"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CVAT.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::CVAT.AutoSDKHttpResponse<byte[]>> QualityRetrieveReportRequirementConfusionAsTextAsResponseAsync(
            int id,
            int requirement,
            global::CVAT.QualityRetrieveReportRequirementConfusionFormat? format = default,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}