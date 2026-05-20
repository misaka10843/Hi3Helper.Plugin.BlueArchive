using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.InteropServices.Marshalling;
using System.Threading;
using System.Threading.Tasks;
using Hi3Helper.Plugin.Core.Management;
using Hi3Helper.Plugin.Core.Management.Api;
using Hi3Helper.Plugin.Core.Management.PresetConfig;
using Hi3Helper.Plugin.BlueArchive.Management.Api;

namespace Hi3Helper.Plugin.BlueArchive.Management.PresetConfig;

[GeneratedComClass]
public partial class BlueArchiveJpPresetConfig : PluginPresetConfigBase
{
    private const string ExEcutableName = "BlueArchive.exe";
    private const string JpApiBaseUrl = "https://api-launcher-jp.yo-star.com/api/launcher";
    private const string JpAuthSalt = "DE7108E9B2842FD460F4777702727869";
    private const string JpAuthGameId = "BlueArchive_JP";
    private const string JpLauncherVersion = "1.3.0";

    [field: AllowNull] [field: MaybeNull] public override string GameName => field ??= "Blue Archive";
    [field: AllowNull] [field: MaybeNull] public override string GameExecutableName => field ??= ExEcutableName;

    public override string GameAppDataPath
    {
        get
        {
            string? gamePath = null;
            GameManager?.GetGamePath(out gamePath);
            if (!string.IsNullOrEmpty(gamePath))
            {
                var dataFolderName = Path.GetFileNameWithoutExtension(GameExecutableName) + "_Data";
                return Path.Combine(gamePath, dataFolderName);
            }

            return string.Empty;
        }
    }

    [field: AllowNull] [field: MaybeNull] public override string GameLogFileName => field ??= "Player.log";
    [field: AllowNull] [field: MaybeNull] public override string GameVendorName => field ??= "Yostar";
    [field: AllowNull] [field: MaybeNull] public override string GameRegistryKeyName => field ??= "BlueArchive";
    [field: AllowNull] [field: MaybeNull] public override string ProfileName => field ??= "BlueArchiveJp";

    [field: AllowNull]
    [field: MaybeNull]
    public override string ZoneDescription => field ??= "Yostarが提供する学園×バトルRPG『ブルーアーカイブ』の公式サイトです。";

    [field: AllowNull] [field: MaybeNull] public override string ZoneName => field ??= "Japan";
    [field: AllowNull] [field: MaybeNull] public override string ZoneFullName => field ??= "BlueArchive (Japan)";
    [field: AllowNull] [field: MaybeNull] public override string ZoneLogoUrl => field ??= "";
    [field: AllowNull] [field: MaybeNull] public override string ZonePosterUrl => field ??= "";

    [field: AllowNull]
    [field: MaybeNull]
    public override string ZoneHomePageUrl => field ??= "https://bluearchive.jp/";

    public override GameReleaseChannel ReleaseChannel => GameReleaseChannel.Public;

    [field: AllowNull] [field: MaybeNull] public override string GameMainLanguage => field ??= "ja-JP";

    [field: AllowNull] [field: MaybeNull] public override string LauncherGameDirectoryName => field ??= "BlueArchive_JP";

    [field: AllowNull]
    [field: MaybeNull]
    public override List<string> SupportedLanguages => field ??= ["Japanese"];

    public override ILauncherApiMedia? LauncherApiMedia
    {
        get => field ??= new BlueArchiveLauncherApiMedia(JpApiBaseUrl, JpAuthSalt, JpAuthGameId, JpLauncherVersion);
        set;
    }

    public override ILauncherApiNews? LauncherApiNews
    {
        get => field ??= new BlueArchiveLauncherApiNews(JpApiBaseUrl, JpAuthSalt, JpAuthGameId, JpLauncherVersion);
        set;
    }

    public override IGameManager? GameManager
    {
        get => field ??= new BlueArchiveGameManager(
            ExEcutableName,
            JpApiBaseUrl,
            JpAuthSalt,
            JpAuthGameId,
            JpLauncherVersion);
        set;
    }

    public override IGameInstaller? GameInstaller
    {
        get => field ??= new BlueArchiveGameInstaller(GameManager!);
        set;
    }

    protected override Task<int> InitAsync(CancellationToken token)
    {
        return Task.FromResult(0);
    }
}