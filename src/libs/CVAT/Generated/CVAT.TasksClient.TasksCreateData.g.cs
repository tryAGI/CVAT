
#nullable enable

namespace CVAT
{
    public partial class TasksClient
    {


        private static readonly global::CVAT.EndPointSecurityRequirement s_TasksCreateDataSecurityRequirement0 =
            new global::CVAT.EndPointSecurityRequirement
            {
                Authorizations = new global::CVAT.EndPointAuthorizationRequirement[]
                {                    new global::CVAT.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "HttpBearer",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::CVAT.EndPointSecurityRequirement[] s_TasksCreateDataSecurityRequirements =
            new global::CVAT.EndPointSecurityRequirement[]
            {                s_TasksCreateDataSecurityRequirement0,
            };
        partial void PrepareTasksCreateDataArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref bool? uploadFinish,
            ref bool? uploadMultiple,
            ref bool? uploadStart,
            ref int id,
            global::CVAT.DataRequest request);
        partial void PrepareTasksCreateDataRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            bool? uploadFinish,
            bool? uploadMultiple,
            bool? uploadStart,
            int id,
            global::CVAT.DataRequest request);
        partial void ProcessTasksCreateDataResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessTasksCreateDataResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Attach data to a task<br/>
        /// Allows to upload data (images, video, etc.) to a task.<br/>
        /// Supports the TUS open file uploading protocol (https://tus.io/).<br/>
        /// Supports the following protocols:<br/>
        /// 1. A single Data request<br/>
        /// and<br/>
        /// 2.1. An Upload-Start request<br/>
        /// 2.2.a. Regular TUS protocol requests (Upload-Length + Chunks)<br/>
        /// 2.2.b. Upload-Multiple requests<br/>
        /// 2.3. An Upload-Finish request<br/>
        /// Requests:<br/>
        /// - Data - POST, no extra headers or 'Upload-Start' + 'Upload-Finish' headers.<br/>
        ///   Contains data in the body.<br/>
        /// - Upload-Start - POST, has an 'Upload-Start' header. No body is expected.<br/>
        /// - Upload-Length - POST, has an 'Upload-Length' header (see the TUS specification)<br/>
        /// - Chunk - HEAD/PATCH (see the TUS specification). Sent to /data/&lt;file id&gt; endpoints.<br/>
        /// - Upload-Finish - POST, has an 'Upload-Finish' header. Can contain data in the body.<br/>
        /// - Upload-Multiple - POST, has an 'Upload-Multiple' header. Contains data in the body.<br/>
        /// The 'Upload-Finish' request allows to specify the uploaded files should be ordered.<br/>
        /// This may be needed if the files can be sent unordered. To state that the input files<br/>
        /// are sent ordered, pass an empty list of files in the 'upload_file_order' field.<br/>
        /// If the files are sent unordered, the ordered file list is expected<br/>
        /// in the 'upload_file_order' field. It must be a list of string file paths,<br/>
        /// relative to the dataset root.<br/>
        /// Example:<br/>
        /// files = [<br/>
        ///     "cats/cat_1.jpg",<br/>
        ///     "dogs/dog2.jpg",<br/>
        ///     "image_3.png",<br/>
        ///     ...<br/>
        /// ]<br/>
        /// Independently of the file declaration field used<br/>
        /// ('client_files', 'server_files', etc.), when the 'predefined'<br/>
        /// sorting method is selected, the uploaded files will be ordered according<br/>
        /// to the '.jsonl' manifest file, if it is found in the list of files.<br/>
        /// For archives (e.g. '.zip'), a manifest file ('*.jsonl') is required when using<br/>
        /// the 'predefined' file ordering. Such file must be provided next to the archive<br/>
        /// in the list of files. Read more about manifest files here:<br/>
        /// https://docs.cvat.ai/docs/manual/advanced/dataset_manifest/<br/>
        /// After all data is sent, the operation status can be retrieved via<br/>
        /// the `GET /api/requests/&lt;rq_id&gt;`, where **rq_id** is request ID returned for this request.<br/>
        /// Once data is attached to a task, it cannot be detached or replaced.
        /// </summary>
        /// <param name="uploadFinish"></param>
        /// <param name="uploadMultiple"></param>
        /// <param name="uploadStart"></param>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CVAT.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::CVAT.DataResponse> TasksCreateDataAsync(
            int id,

            global::CVAT.DataRequest request,
            bool? uploadFinish = default,
            bool? uploadMultiple = default,
            bool? uploadStart = default,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await TasksCreateDataAsResponseAsync(
                id: id,

                request: request,
                uploadFinish: uploadFinish,
                uploadMultiple: uploadMultiple,
                uploadStart: uploadStart,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Attach data to a task<br/>
        /// Allows to upload data (images, video, etc.) to a task.<br/>
        /// Supports the TUS open file uploading protocol (https://tus.io/).<br/>
        /// Supports the following protocols:<br/>
        /// 1. A single Data request<br/>
        /// and<br/>
        /// 2.1. An Upload-Start request<br/>
        /// 2.2.a. Regular TUS protocol requests (Upload-Length + Chunks)<br/>
        /// 2.2.b. Upload-Multiple requests<br/>
        /// 2.3. An Upload-Finish request<br/>
        /// Requests:<br/>
        /// - Data - POST, no extra headers or 'Upload-Start' + 'Upload-Finish' headers.<br/>
        ///   Contains data in the body.<br/>
        /// - Upload-Start - POST, has an 'Upload-Start' header. No body is expected.<br/>
        /// - Upload-Length - POST, has an 'Upload-Length' header (see the TUS specification)<br/>
        /// - Chunk - HEAD/PATCH (see the TUS specification). Sent to /data/&lt;file id&gt; endpoints.<br/>
        /// - Upload-Finish - POST, has an 'Upload-Finish' header. Can contain data in the body.<br/>
        /// - Upload-Multiple - POST, has an 'Upload-Multiple' header. Contains data in the body.<br/>
        /// The 'Upload-Finish' request allows to specify the uploaded files should be ordered.<br/>
        /// This may be needed if the files can be sent unordered. To state that the input files<br/>
        /// are sent ordered, pass an empty list of files in the 'upload_file_order' field.<br/>
        /// If the files are sent unordered, the ordered file list is expected<br/>
        /// in the 'upload_file_order' field. It must be a list of string file paths,<br/>
        /// relative to the dataset root.<br/>
        /// Example:<br/>
        /// files = [<br/>
        ///     "cats/cat_1.jpg",<br/>
        ///     "dogs/dog2.jpg",<br/>
        ///     "image_3.png",<br/>
        ///     ...<br/>
        /// ]<br/>
        /// Independently of the file declaration field used<br/>
        /// ('client_files', 'server_files', etc.), when the 'predefined'<br/>
        /// sorting method is selected, the uploaded files will be ordered according<br/>
        /// to the '.jsonl' manifest file, if it is found in the list of files.<br/>
        /// For archives (e.g. '.zip'), a manifest file ('*.jsonl') is required when using<br/>
        /// the 'predefined' file ordering. Such file must be provided next to the archive<br/>
        /// in the list of files. Read more about manifest files here:<br/>
        /// https://docs.cvat.ai/docs/manual/advanced/dataset_manifest/<br/>
        /// After all data is sent, the operation status can be retrieved via<br/>
        /// the `GET /api/requests/&lt;rq_id&gt;`, where **rq_id** is request ID returned for this request.<br/>
        /// Once data is attached to a task, it cannot be detached or replaced.
        /// </summary>
        /// <param name="uploadFinish"></param>
        /// <param name="uploadMultiple"></param>
        /// <param name="uploadStart"></param>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::CVAT.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::CVAT.AutoSDKHttpResponse<global::CVAT.DataResponse>> TasksCreateDataAsResponseAsync(
            int id,

            global::CVAT.DataRequest request,
            bool? uploadFinish = default,
            bool? uploadMultiple = default,
            bool? uploadStart = default,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareTasksCreateDataArguments(
                httpClient: HttpClient,
                uploadFinish: ref uploadFinish,
                uploadMultiple: ref uploadMultiple,
                uploadStart: ref uploadStart,
                id: ref id,
                request: request);


            var __authorizations = global::CVAT.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_TasksCreateDataSecurityRequirements,
                operationName: "TasksCreateDataAsync");

            using var __timeoutCancellationTokenSource = global::CVAT.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::CVAT.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::CVAT.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: false);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::CVAT.PathBuilder(
                                path: $"/api/tasks/{id}/data/",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::CVAT.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }

            if (uploadFinish != default)
            {
                __httpRequest.Headers.TryAddWithoutValidation("Upload-Finish", uploadFinish.ToString());
            }
            if (uploadMultiple != default)
            {
                __httpRequest.Headers.TryAddWithoutValidation("Upload-Multiple", uploadMultiple.ToString());
            }
            if (uploadStart != default)
            {
                __httpRequest.Headers.TryAddWithoutValidation("Upload-Start", uploadStart.ToString());
            }


                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            if (request.ChunkSize != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ChunkSize, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"chunk_size\"");

                            }
                            if (request.ImageQuality != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.ImageQuality, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"image_quality\"");

                            }
                            if (request.StartFrame != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.StartFrame, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"start_frame\"");

                            }
                            if (request.StopFrame != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.StopFrame, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"stop_frame\"");

                            }
                            if (request.FrameFilter != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.FrameFilter ?? string.Empty),
                                    name: "\"frame_filter\"");

                            }
                            if (request.ClientFiles != default)
                            {

                                for (var __iClientFiles = 0; __iClientFiles < request.ClientFiles.Count; __iClientFiles++)
                                {
                                    var __contentClientFiles = new global::System.Net.Http.ByteArrayContent(request.ClientFiles[__iClientFiles]);
                                __contentClientFiles.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
                                    __httpRequestContent.Add(
                                        content: __contentClientFiles,
                                        name: "\"client_files\"",
                                        fileName: $"\"file{__iClientFiles}.bin\"");
                                    if (__contentClientFiles.Headers.ContentDisposition != null)
                                    {
                                        __contentClientFiles.Headers.ContentDisposition.FileNameStar = null;
                                    }
                                }

                            }
                            if (request.ServerFiles != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ServerFiles!, x => x))}]"),
                                    name: "\"server_files\"");

                            }
                            if (request.RemoteFiles != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.RemoteFiles!, x => x))}]"),
                                    name: "\"remote_files\"");

                            }
                            if (request.UseZipChunks != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.UseZipChunks, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"use_zip_chunks\"");

                            }
                            if (request.ServerFilesExclude != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.ServerFilesExclude!, x => x))}]"),
                                    name: "\"server_files_exclude\"");

                            }
                            if (request.CloudStorageId != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.CloudStorageId, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"cloud_storage_id\"");

                            }
                            if (request.UseCache != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.UseCache, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"use_cache\"");

                            }
                            if (request.CopyData != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.CopyData, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"copy_data\"");

                            }
                            if (request.StorageMethod != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.StorageMethod).HasValue ? (request.StorageMethod).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"storage_method\"");

                            }
                            if (request.SortingMethod != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.SortingMethod).HasValue ? (request.SortingMethod).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"sorting_method\"");

                            }
                            if (request.FilenamePattern != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.FilenamePattern ?? string.Empty),
                                    name: "\"filename_pattern\"");

                            }
                            if (request.JobFileMapping != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.JobFileMapping!, x => x.ToString() ?? string.Empty))}]"),
                                    name: "\"job_file_mapping\"");

                            }
                            if (request.UploadFileOrder != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent($"[{string.Join(",", global::System.Linq.Enumerable.Select(request.UploadFileOrder!, x => x))}]"),
                                    name: "\"upload_file_order\"");

                            }
                            if (request.ValidationParams != default)
                            {

                                var __contentValidationParams = new global::System.Net.Http.StringContent((request.ValidationParams!).ToJson(JsonSerializerContext));
                                __contentValidationParams.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
                                __httpRequestContent.Add(
                                    content: __contentValidationParams,
                                    name: "\"validation_params\"");
                            }

                            __httpRequest.Content = __httpRequestContent;

                global::CVAT.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareTasksCreateDataRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    uploadFinish: uploadFinish,
                    uploadMultiple: uploadMultiple,
                    uploadStart: uploadStart,
                    id: id,
                    request: request);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::CVAT.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::CVAT.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "TasksCreateData",
                                methodName: "TasksCreateDataAsync",
                                pathTemplate: "$\"/api/tasks/{id}/data/\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::CVAT.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::CVAT.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::CVAT.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::CVAT.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "TasksCreateData",
                                methodName: "TasksCreateDataAsync",
                                pathTemplate: "$\"/api/tasks/{id}/data/\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::CVAT.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::CVAT.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::CVAT.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::CVAT.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::CVAT.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::CVAT.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "TasksCreateData",
                                methodName: "TasksCreateDataAsync",
                                pathTemplate: "$\"/api/tasks/{id}/data/\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::CVAT.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessTasksCreateDataResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::CVAT.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::CVAT.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "TasksCreateData",
                                methodName: "TasksCreateDataAsync",
                                pathTemplate: "$\"/api/tasks/{id}/data/\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::CVAT.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::CVAT.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "TasksCreateData",
                                methodName: "TasksCreateDataAsync",
                                pathTemplate: "$\"/api/tasks/{id}/data/\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessTasksCreateDataResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::CVAT.DataResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::CVAT.AutoSDKHttpResponse<global::CVAT.DataResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::CVAT.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::CVAT.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::CVAT.DataResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::CVAT.AutoSDKHttpResponse<global::CVAT.DataResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::CVAT.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::CVAT.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Attach data to a task<br/>
        /// Allows to upload data (images, video, etc.) to a task.<br/>
        /// Supports the TUS open file uploading protocol (https://tus.io/).<br/>
        /// Supports the following protocols:<br/>
        /// 1. A single Data request<br/>
        /// and<br/>
        /// 2.1. An Upload-Start request<br/>
        /// 2.2.a. Regular TUS protocol requests (Upload-Length + Chunks)<br/>
        /// 2.2.b. Upload-Multiple requests<br/>
        /// 2.3. An Upload-Finish request<br/>
        /// Requests:<br/>
        /// - Data - POST, no extra headers or 'Upload-Start' + 'Upload-Finish' headers.<br/>
        ///   Contains data in the body.<br/>
        /// - Upload-Start - POST, has an 'Upload-Start' header. No body is expected.<br/>
        /// - Upload-Length - POST, has an 'Upload-Length' header (see the TUS specification)<br/>
        /// - Chunk - HEAD/PATCH (see the TUS specification). Sent to /data/&lt;file id&gt; endpoints.<br/>
        /// - Upload-Finish - POST, has an 'Upload-Finish' header. Can contain data in the body.<br/>
        /// - Upload-Multiple - POST, has an 'Upload-Multiple' header. Contains data in the body.<br/>
        /// The 'Upload-Finish' request allows to specify the uploaded files should be ordered.<br/>
        /// This may be needed if the files can be sent unordered. To state that the input files<br/>
        /// are sent ordered, pass an empty list of files in the 'upload_file_order' field.<br/>
        /// If the files are sent unordered, the ordered file list is expected<br/>
        /// in the 'upload_file_order' field. It must be a list of string file paths,<br/>
        /// relative to the dataset root.<br/>
        /// Example:<br/>
        /// files = [<br/>
        ///     "cats/cat_1.jpg",<br/>
        ///     "dogs/dog2.jpg",<br/>
        ///     "image_3.png",<br/>
        ///     ...<br/>
        /// ]<br/>
        /// Independently of the file declaration field used<br/>
        /// ('client_files', 'server_files', etc.), when the 'predefined'<br/>
        /// sorting method is selected, the uploaded files will be ordered according<br/>
        /// to the '.jsonl' manifest file, if it is found in the list of files.<br/>
        /// For archives (e.g. '.zip'), a manifest file ('*.jsonl') is required when using<br/>
        /// the 'predefined' file ordering. Such file must be provided next to the archive<br/>
        /// in the list of files. Read more about manifest files here:<br/>
        /// https://docs.cvat.ai/docs/manual/advanced/dataset_manifest/<br/>
        /// After all data is sent, the operation status can be retrieved via<br/>
        /// the `GET /api/requests/&lt;rq_id&gt;`, where **rq_id** is request ID returned for this request.<br/>
        /// Once data is attached to a task, it cannot be detached or replaced.
        /// </summary>
        /// <param name="uploadFinish"></param>
        /// <param name="uploadMultiple"></param>
        /// <param name="uploadStart"></param>
        /// <param name="id"></param>
        /// <param name="chunkSize">
        /// Maximum number of frames per chunk
        /// </param>
        /// <param name="imageQuality">
        /// Image quality to use during annotation, required for image and video-based tasks
        /// </param>
        /// <param name="startFrame">
        /// First frame index
        /// </param>
        /// <param name="stopFrame">
        /// Last frame index
        /// </param>
        /// <param name="frameFilter">
        /// Frame filter. The only supported syntax is: 'step=N'
        /// </param>
        /// <param name="clientFiles">
        /// Uploaded files.<br/>
        /// Must contain all files from job_file_mapping if job_file_mapping is not empty.<br/>
        /// Default Value: []
        /// </param>
        /// <param name="serverFiles">
        /// Paths to files from a file share mounted on the server, or from a cloud storage.<br/>
        /// Must contain all files from job_file_mapping if job_file_mapping is not empty.<br/>
        /// Default Value: []
        /// </param>
        /// <param name="remoteFiles">
        /// Direct download URLs for files.<br/>
        /// Must contain all files from job_file_mapping if job_file_mapping is not empty.<br/>
        /// Default Value: []
        /// </param>
        /// <param name="useZipChunks">
        /// When true, video chunks will be represented as zip archives with decoded video frames.<br/>
        /// When false, video chunks are represented as video segments<br/>
        /// Default Value: false
        /// </param>
        /// <param name="serverFilesExclude">
        /// Paths to files and directories from a file share mounted on the server, or from a cloud storage<br/>
        /// that should be excluded from the directories specified in server_files.<br/>
        /// This option cannot be used together with filename_pattern.<br/>
        /// The server_files_exclude parameter cannot be used to exclude a part of dataset from an archive.<br/>
        /// Examples:<br/>
        /// Exclude all files from subfolder 'sub/sub_1/sub_2'and single file 'sub/image.jpg' from specified folder:<br/>
        /// server_files = ['sub/'], server_files_exclude = ['sub/sub_1/sub_2/', 'sub/image.jpg']<br/>
        /// Exclude all cloud storage files with prefix 'sub' from the content of manifest file:<br/>
        /// server_files = ['manifest.jsonl'], server_files_exclude = ['sub/']<br/>
        /// Default Value: []
        /// </param>
        /// <param name="cloudStorageId">
        /// If not null, the files referenced by server_files will be retrieved<br/>
        /// from the cloud storage with the specified ID.<br/>
        /// The cloud storages applicable depend on the context.<br/>
        /// In the user sandbox, only the user sandbox cloud storages can be used.<br/>
        /// In an organization, only the organization cloud storages can be used.<br/>
        /// Included only in requests
        /// </param>
        /// <param name="useCache">
        /// Enable or disable task data chunk caching for the task.<br/>
        /// Read more: https://docs.cvat.ai/docs/manual/advanced/data_on_fly/<br/>
        /// Default Value: false
        /// </param>
        /// <param name="copyData">
        /// Copy data from the server file share to CVAT during the task creation.<br/>
        /// This will create a copy of the data, making the server independent from<br/>
        /// the file share availability<br/>
        /// Default Value: false
        /// </param>
        /// <param name="storageMethod">
        /// * `cache` - CACHE<br/>
        /// * `file_system` - FILE_SYSTEM
        /// </param>
        /// <param name="sortingMethod">
        /// * `lexicographical` - LEXICOGRAPHICAL<br/>
        /// * `natural` - NATURAL<br/>
        /// * `predefined` - PREDEFINED<br/>
        /// * `random` - RANDOM
        /// </param>
        /// <param name="filenamePattern">
        /// A filename filter for cloud storage files<br/>
        /// listed in the manifest. Supports fnmatch wildcards.<br/>
        /// Read more: https://docs.python.org/3/library/fnmatch.html
        /// </param>
        /// <param name="jobFileMapping">
        /// Represents a file-to-job mapping.<br/>
        /// Useful to specify a custom job configuration during task creation.<br/>
        /// This option is not compatible with most other job split-related options.<br/>
        /// Files in the jobs must not overlap or repeat.<br/>
        /// Job file mapping files must be a subset of the input files.<br/>
        /// If directories are specified in server_files, all files obtained by recursive search<br/>
        /// in the specified directories will be used as input files.<br/>
        /// In case of missing items in the input files, an error will be raised.<br/>
        /// Example:<br/>
        /// [<br/>
        ///     ["file1.jpg", "file2.jpg"], # job #1 files<br/>
        ///     ["file3.png"], # job #2 files<br/>
        ///     ["file4.jpg", "file5.png", "file6.bmp"], # job #3 files<br/>
        /// ]<br/>
        /// Included only in requests
        /// </param>
        /// <param name="uploadFileOrder">
        /// Allows to specify file order for client_file uploads.<br/>
        /// Only valid with the "predefined" sorting method selected.<br/>
        /// To state that the input files are sent in the correct order,<br/>
        /// pass an empty list.<br/>
        /// If you want to send files in an arbitrary order<br/>
        /// and reorder them afterwards on the server,<br/>
        /// pass the list of file names in the required order.<br/>
        /// Included only in requests
        /// </param>
        /// <param name="validationParams"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::CVAT.DataResponse> TasksCreateDataAsync(
            int id,
            bool? uploadFinish = default,
            bool? uploadMultiple = default,
            bool? uploadStart = default,
            int? chunkSize = default,
            int? imageQuality = default,
            int? startFrame = default,
            int? stopFrame = default,
            string? frameFilter = default,
            global::System.Collections.Generic.IList<byte[]>? clientFiles = default,
            global::System.Collections.Generic.IList<string>? serverFiles = default,
            global::System.Collections.Generic.IList<string>? remoteFiles = default,
            bool? useZipChunks = default,
            global::System.Collections.Generic.IList<string>? serverFilesExclude = default,
            int? cloudStorageId = default,
            bool? useCache = default,
            bool? copyData = default,
            global::CVAT.StorageMethod? storageMethod = default,
            global::CVAT.SortingMethod? sortingMethod = default,
            string? filenamePattern = default,
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<string>>? jobFileMapping = default,
            global::System.Collections.Generic.IList<string>? uploadFileOrder = default,
            global::CVAT.ValidationParamsRequest? validationParams = default,
            global::CVAT.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::CVAT.DataRequest
            {
                ChunkSize = chunkSize,
                ImageQuality = imageQuality,
                StartFrame = startFrame,
                StopFrame = stopFrame,
                FrameFilter = frameFilter,
                ClientFiles = clientFiles,
                ServerFiles = serverFiles,
                RemoteFiles = remoteFiles,
                UseZipChunks = useZipChunks,
                ServerFilesExclude = serverFilesExclude,
                CloudStorageId = cloudStorageId,
                UseCache = useCache,
                CopyData = copyData,
                StorageMethod = storageMethod,
                SortingMethod = sortingMethod,
                FilenamePattern = filenamePattern,
                JobFileMapping = jobFileMapping,
                UploadFileOrder = uploadFileOrder,
                ValidationParams = validationParams,
            };

            return await TasksCreateDataAsync(
                uploadFinish: uploadFinish,
                uploadMultiple: uploadMultiple,
                uploadStart: uploadStart,
                id: id,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}