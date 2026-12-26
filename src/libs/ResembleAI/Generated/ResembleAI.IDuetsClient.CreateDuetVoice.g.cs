#nullable enable

namespace ResembleAI
{
    public partial interface IDuetsClient
    {
        /// <summary>
        /// Create custom duet voice<br/>
        /// Create a custom voice for duet generation
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ResembleAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ResembleAI.DuetsCreateDuetVoiceResponse200> CreateDuetVoiceAsync(

            global::ResembleAI.CreateDuetVoiceRequest request,
            global::ResembleAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create custom duet voice<br/>
        /// Create a custom voice for duet generation
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ResembleAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ResembleAI.AutoSDKHttpResponse<global::ResembleAI.DuetsCreateDuetVoiceResponse200>> CreateDuetVoiceAsResponseAsync(

            global::ResembleAI.CreateDuetVoiceRequest request,
            global::ResembleAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create custom duet voice<br/>
        /// Create a custom voice for duet generation
        /// </summary>
        /// <param name="name">
        /// Voice name
        /// </param>
        /// <param name="stylePrompt">
        /// Optional style prompt
        /// </param>
        /// <param name="audio">
        /// Audio file (MP3/WAV/M4A/OGG/AAC/FLAC max 10 MB)
        /// </param>
        /// <param name="audioname">
        /// Audio file (MP3/WAV/M4A/OGG/AAC/FLAC max 10 MB)
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::ResembleAI.DuetsCreateDuetVoiceResponse200> CreateDuetVoiceAsync(
            string name,
            byte[] audio,
            string audioname,
            string? stylePrompt = default,
            global::ResembleAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create custom duet voice<br/>
        /// Create a custom voice for duet generation
        /// </summary>
        /// <param name="name">
        /// Voice name
        /// </param>
        /// <param name="stylePrompt">
        /// Optional style prompt
        /// </param>
        /// <param name="audio">
        /// Audio file (MP3/WAV/M4A/OGG/AAC/FLAC max 10 MB)
        /// </param>
        /// <param name="audioname">
        /// Audio file (MP3/WAV/M4A/OGG/AAC/FLAC max 10 MB)
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ResembleAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ResembleAI.DuetsCreateDuetVoiceResponse200> CreateDuetVoiceAsync(
            string name,
            global::System.IO.Stream audio,
            string audioname,
            string? stylePrompt = default,
            global::ResembleAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create custom duet voice<br/>
        /// Create a custom voice for duet generation
        /// </summary>
        /// <param name="name">
        /// Voice name
        /// </param>
        /// <param name="stylePrompt">
        /// Optional style prompt
        /// </param>
        /// <param name="audio">
        /// Audio file (MP3/WAV/M4A/OGG/AAC/FLAC max 10 MB)
        /// </param>
        /// <param name="audioname">
        /// Audio file (MP3/WAV/M4A/OGG/AAC/FLAC max 10 MB)
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ResembleAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ResembleAI.AutoSDKHttpResponse<global::ResembleAI.DuetsCreateDuetVoiceResponse200>> CreateDuetVoiceAsResponseAsync(
            string name,
            global::System.IO.Stream audio,
            string audioname,
            string? stylePrompt = default,
            global::ResembleAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Create custom duet voice<br/>
        /// Create a custom voice for duet generation
        /// </summary>
        /// <param name="name">
        /// Voice name
        /// </param>
        /// <param name="stylePrompt">
        /// Optional style prompt
        /// </param>
        /// <param name="audio">
        /// The memory to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioname">
        /// Audio file (MP3/WAV/M4A/OGG/AAC/FLAC max 10 MB)
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ResembleAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ResembleAI.DuetsCreateDuetVoiceResponse200> CreateDuetVoiceAsync(
            string name,
            global::System.ReadOnlyMemory<byte> audio,
            string audioname,
            string? stylePrompt = default,
            global::ResembleAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create custom duet voice<br/>
        /// Create a custom voice for duet generation
        /// </summary>
        /// <param name="name">
        /// Voice name
        /// </param>
        /// <param name="stylePrompt">
        /// Optional style prompt
        /// </param>
        /// <param name="audio">
        /// The sequence to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioname">
        /// Audio file (MP3/WAV/M4A/OGG/AAC/FLAC max 10 MB)
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::ResembleAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::ResembleAI.DuetsCreateDuetVoiceResponse200> CreateDuetVoiceAsync(
            string name,
            global::System.Buffers.ReadOnlySequence<byte> audio,
            string audioname,
            string? stylePrompt = default,
            global::ResembleAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}