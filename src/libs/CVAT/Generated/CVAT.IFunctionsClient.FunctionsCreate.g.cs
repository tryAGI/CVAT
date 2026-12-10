#nullable enable

namespace CVAT
{
    public partial interface IFunctionsClient
    {
        /// <summary>
        /// Create a function
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CVAT.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::CVAT.Function> FunctionsCreateAsync(

            global::CVAT.FunctionRequest request,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a function
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CVAT.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::CVAT.AutoSDKHttpResponse<global::CVAT.Function>> FunctionsCreateAsResponseAsync(

            global::CVAT.FunctionRequest request,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a function
        /// </summary>
        /// <param name="provider"></param>
        /// <param name="url"></param>
        /// <param name="apiKey">
        /// Included only in requests
        /// </param>
        /// <param name="name"></param>
        /// <param name="description">
        /// Markdown description for a native function.
        /// </param>
        /// <param name="preview">
        /// Base64-encoded JPEG preview image for a native function.<br/>
        /// Included only in requests
        /// </param>
        /// <param name="kind">
        /// * `detector` - Detector<br/>
        /// * `interactor` - Interactor<br/>
        /// * `reid` - Reid<br/>
        /// * `tracker` - Tracker
        /// </param>
        /// <param name="labelsV2"></param>
        /// <param name="minPosPoints"></param>
        /// <param name="minNegPoints"></param>
        /// <param name="startswithBox"></param>
        /// <param name="startswithBoxOptional"></param>
        /// <param name="supportedShapeTypes"></param>
        /// <param name="visibility">
        /// Default Value: private
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::CVAT.Function> FunctionsCreateAsync(
            string provider,
            string? url = default,
            string? apiKey = default,
            string? name = default,
            string? description = default,
            string? preview = default,
            global::CVAT.KindEnum? kind = default,
            global::System.Collections.Generic.IList<global::CVAT.FunctionLabelRequest>? labelsV2 = default,
            int? minPosPoints = default,
            int? minNegPoints = default,
            bool? startswithBox = default,
            bool? startswithBoxOptional = default,
            global::System.Collections.Generic.IList<global::CVAT.ShapeType>? supportedShapeTypes = default,
            global::CVAT.VisibilityEnum? visibility = default,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}