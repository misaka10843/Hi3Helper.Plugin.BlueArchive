using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Hi3Helper.Plugin.Core;
using Microsoft.Extensions.Logging;

namespace Hi3Helper.Plugin.BlueArchive.Management.Api;

public static class BlueArchiveApiHelper
{
    /// <summary>
    ///     生成 Yostar 启动器 API 所需的 Authorization Header 字符串
    /// </summary>
    /// <param name="salt">区服专用 Salt</param>
    /// <param name="gameId">区服专用 GameId</param>
    /// <param name="launcherVersion">启动器版本号（各区服在 preset config 中维护）</param>
    /// <param name="postData">如果是 GET 请求，传入空字符串即可</param>
    public static string GetAuthHeaderString(
        string salt,
        string gameId,
        string launcherVersion,
        string postData = "")
    {
        try
        {
            var time = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            // 严格构建 head 对象
            var head = new BlueArchiveAuthHead
            {
                GameTag = gameId,
                Time = time,
                Version = launcherVersion
            };

            var headJson = JsonSerializer.Serialize(head, BlueArchiveApiContext.Default.BlueArchiveAuthHead);

            var stringToSign = headJson + postData + salt;

            var sign = CalculateMD5(stringToSign).ToLowerInvariant();

            var authHeader = new BlueArchiveAuthHeader
            {
                Head = head,
                Sign = sign
            };

            return JsonSerializer.Serialize(authHeader, BlueArchiveApiContext.Default.BlueArchiveAuthHeader);
        }
        catch (Exception ex)
        {
            SharedStatic.InstanceLogger.LogError($"[BlueArchiveApiHelper] Failed to generate Auth Header: {ex}");
            return string.Empty;
        }
    }

    private static string CalculateMD5(string input)
    {
        using var md5 = MD5.Create();
        var inputBytes = Encoding.UTF8.GetBytes(input);
        var hashBytes = md5.ComputeHash(inputBytes);
        return Convert.ToHexString(hashBytes);
    }
}