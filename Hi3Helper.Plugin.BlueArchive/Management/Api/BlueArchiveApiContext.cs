using System.Text.Json.Serialization;

namespace Hi3Helper.Plugin.BlueArchive.Management.Api;

[JsonSourceGenerationOptions(
    WriteIndented = false,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(BlueArchiveBaseResponse<BlueArchiveGameConfigData>))]
[JsonSerializable(typeof(BlueArchiveBaseResponse<BlueArchiveCdnData>))]
[JsonSerializable(typeof(BlueArchiveBaseResponse<BlueArchiveBaseConfigData>))]
[JsonSerializable(typeof(BlueArchiveBaseResponse<BlueArchiveResourceData>))]
[JsonSerializable(typeof(BlueArchiveBaseResponse<BlueArchiveConfigJsonData>))]
[JsonSerializable(typeof(BlueArchiveManifest))]
[JsonSerializable(typeof(BlueArchiveLocalManifest))]
[JsonSerializable(typeof(BlueArchiveAuthHead))]
[JsonSerializable(typeof(BlueArchiveAuthHeader))]
public partial class BlueArchiveApiContext : JsonSerializerContext
{
}