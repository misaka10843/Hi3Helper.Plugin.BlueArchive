using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.InteropServices.Marshalling;
using System.Threading;
using System.Threading.Tasks;
using Hi3Helper.Plugin.Core;
using Hi3Helper.Plugin.Core.Management.Api;
using Hi3Helper.Plugin.Core.Utility;
using Microsoft.Extensions.Logging;

namespace Hi3Helper.Plugin.BlueArchive.Management.Api;

[GeneratedComClass]
public partial class BlueArchiveLauncherApiMedia : LauncherApiMediaBase
{
    private readonly string _apiBaseUrl;
    private readonly string _authGameId;

    private readonly string _authLauncherVersion;
    private readonly string _authSalt;

    private string? _backgroundUrl;

    public BlueArchiveLauncherApiMedia(
        string apiBaseUrl,
        string authSalt,
        string authGameId,
        string authLauncherVersion)
    {
        _apiBaseUrl = apiBaseUrl;
        _authSalt = authSalt;
        _authGameId = authGameId;
        _authLauncherVersion = authLauncherVersion;
    }

    [field: AllowNull] [field: MaybeNull] protected override HttpClient ApiResponseHttpClient { get; set; } = new();

    [field: AllowNull]
    [field: MaybeNull]
    protected HttpClient ApiDownloadHttpClient
    {
        get => field ??= new PluginHttpClientBuilder()
            .SetAllowedDecompression(DecompressionMethods.None)
            .AllowCookies()
            .AllowRedirections()
            .AllowUntrustedCert()
            .Create();
        set;
    }

    protected override string ApiResponseBaseUrl => string.Empty;

    protected override async Task<int> InitAsync(CancellationToken token)
    {
        try
        {
            var url = $"{_apiBaseUrl}/base/config";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.TryAddWithoutValidation("Authorization",
                BlueArchiveApiHelper.GetAuthHeaderString(_authSalt, _authGameId, _authLauncherVersion));

            using var response = await ApiResponseHttpClient.SendAsync(request, token);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync(
                BlueArchiveApiContext.Default.BlueArchiveBaseResponseBlueArchiveBaseConfigData, token);

            if (result?.Code == 200 && result.Data != null)
            {
                var rawUrl = result.Data.LauncherBackgroundImg;
                SharedStatic.InstanceLogger.LogInformation(
                    $"[BlueArchiveMedia] Raw background URL from API: '{rawUrl}'");

                var resolvedUrl = rawUrl;

                if (!string.IsNullOrWhiteSpace(rawUrl)
                    && !Uri.TryCreate(rawUrl, UriKind.Absolute, out _))
                {
                    var cdnRequest =
                        new HttpRequestMessage(HttpMethod.Get, $"{_apiBaseUrl}/advanced/game/download/cdn");
                    cdnRequest.Headers.TryAddWithoutValidation("Authorization",
                        BlueArchiveApiHelper.GetAuthHeaderString(_authSalt, _authGameId, _authLauncherVersion));

                    using var cdnResponse = await ApiResponseHttpClient.SendAsync(cdnRequest, token);
                    cdnResponse.EnsureSuccessStatusCode();

                    var cdnResult = await cdnResponse.Content.ReadFromJsonAsync(
                        BlueArchiveApiContext.Default.BlueArchiveBaseResponseBlueArchiveCdnData, token);

                    if (cdnResult?.Code == 200 && cdnResult.Data != null)
                    {
                        var cdnBase = cdnResult.Data.PrimaryCdn.TrimEnd('/');
                        resolvedUrl = cdnBase + (rawUrl.StartsWith('/') ? rawUrl : "/" + rawUrl);
                        SharedStatic.InstanceLogger.LogInformation(
                            $"[BlueArchiveMedia] Resolved relative URL using CDN: '{resolvedUrl}'");
                    }
                }

                if (!string.IsNullOrWhiteSpace(resolvedUrl)
                    && Uri.TryCreate(resolvedUrl, UriKind.Absolute, out var uri)
                    && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp))
                {
                    _backgroundUrl = resolvedUrl;
                    SharedStatic.InstanceLogger.LogInformation(
                        $"[BlueArchiveMedia] Background URL accepted: {_backgroundUrl}");
                }
                else
                {
                    SharedStatic.InstanceLogger.LogWarning(
                        $"[BlueArchiveMedia] Background URL is not a valid absolute HTTP(S) URI, skipping: '{resolvedUrl}'");
                }
            }

            return 0;
        }
        catch (Exception ex)
        {
            SharedStatic.InstanceLogger.LogError($"[BlueArchiveMedia] Failed to init media: {ex}");
            return -1;
        }
    }

    public override void GetBackgroundEntries(out nint handle, out int count, out bool isDisposable,
        out bool isAllocated)
    {
        if (string.IsNullOrEmpty(_backgroundUrl))
        {
            handle = nint.Zero;
            count = 0;
            isDisposable = false;
            isAllocated = false;
            return;
        }

        var memory = PluginDisposableMemory<LauncherPathEntry>.Alloc();
        ref var entry = ref memory[0];

        entry.Write(_backgroundUrl, Span<byte>.Empty);

        handle = memory.AsSafePointer();
        count = 1;
        isDisposable = true;
        isAllocated = true;
    }

    public override void GetBackgroundFlag(out LauncherBackgroundFlag result)
    {
        result = LauncherBackgroundFlag.TypeIsImage;
    }

    public override void GetLogoFlag(out LauncherBackgroundFlag result)
    {
        result = LauncherBackgroundFlag.None;
    }

    public override void GetLogoOverlayEntries(out nint handle, out int count, out bool isDisposable,
        out bool isAllocated)
    {
        handle = nint.Zero;
        count = 0;
        isDisposable = false;
        isAllocated = false;
    }

    public override void GetBackgroundSpriteFps(out float fps)
    {
        fps = 60f;
    }

    protected override async Task DownloadAssetAsyncInner(HttpClient? client, string fileUrl, Stream outputStream,
        PluginDisposableMemory<byte> fileChecksum, PluginFiles.FileReadProgressDelegate? downloadProgress,
        CancellationToken token)
    {
        try
        {
            await base.DownloadAssetAsyncInner(ApiDownloadHttpClient, fileUrl, outputStream, fileChecksum,
                downloadProgress, token);
        }
        catch (Exception ex)
        {
            SharedStatic.InstanceLogger.LogError(
                $"[BlueArchiveMedia] Background download FAILED: {fileUrl}\nException: {ex}");
            throw;
        }
    }

    public override void Dispose()
    {
        if (IsDisposed) return;
        ApiResponseHttpClient?.Dispose();
        ApiDownloadHttpClient?.Dispose();
        base.Dispose();
    }
}