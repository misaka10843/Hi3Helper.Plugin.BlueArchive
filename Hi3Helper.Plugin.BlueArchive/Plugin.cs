using System;
using System.Runtime.InteropServices.Marshalling;
using Hi3Helper.Plugin.Core;
using Hi3Helper.Plugin.Core.Management.PresetConfig;
using Hi3Helper.Plugin.Core.Update;
using Hi3Helper.Plugin.Core.Utility;
using Hi3Helper.Plugin.BlueArchive.Management.PresetConfig;
using Hi3Helper.Plugin.BlueArchive.Utils;
using Microsoft.Extensions.Logging;

namespace Hi3Helper.Plugin.BlueArchive;

[GeneratedComClass]
public partial class BlueArchivePlugin : PluginBase
{
    private static readonly IPluginPresetConfig[] PresetConfigInstances =
    [
        new BlueArchiveJpPresetConfig()
    ];

    private static DateTime _pluginCreationDate = new(2026, 05, 20, 13, 17, 0, DateTimeKind.Utc);

    public override void GetPluginName(out string result)
    {
        result = "Blue Archive Plugin";
    }

    public override void GetPluginDescription(out string result)
    {
        result = "A plugin for Blue Archive in Collapse Launcher";
    }

    public override void GetPluginAuthor(out string result)
    {
        result = "misaka10843";
    }

    public override unsafe void GetPluginCreationDate(out DateTime* result)
    {
        result = _pluginCreationDate.AsPointer();
    }

    public override void GetPresetConfigCount(out int count)
    {
        count = PresetConfigInstances.Length;
    }

    public override void GetPresetConfig(int index, out IPluginPresetConfig presetConfig)
    {
        SharedStatic.InstanceLogger.LogInformation("[BlueArchive] Starting execution...");
        if (index < 0 || index >= PresetConfigInstances.Length)
        {
            SharedStatic.InstanceLogger.LogWarning($"[BlueArchive] Invalid PresetConfig index requested: {index}");
            presetConfig = null!;
            return;
        }

        SharedStatic.InstanceLogger.LogInformation($"[BlueArchive] Loading PresetConfig at index: {index}");
        presetConfig = PresetConfigInstances[index];
    }

    public override void GetPluginSelfUpdater(out IPluginSelfUpdate selfUpdate)
    {
        selfUpdate = new SelfUpdate();
    }

    public override void GetPluginAppIconUrl(out string result)
    {
        result = Convert.ToBase64String(BlueArchiveImageData.BlueArchiveAppIconData);
    }

    public override void GetNotificationPosterUrl(out string result)
    {
        result = Convert.ToBase64String(BlueArchiveImageData.BlueArchivePosterData);
    }
}