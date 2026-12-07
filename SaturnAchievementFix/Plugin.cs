
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace SaturnAchievementFix;

[BepInPlugin( PluginGuid,  PluginName,  PluginVersion)]
public sealed class Plugin : BasePlugin
{
    public const string PluginGuid = "saturn.achievementfix";
    public const string PluginName = "Saturn Achievement Fix";
    public const string PluginVersion = "1.0.0";

    internal static ManualLogSource Logger = null!;

    private Harmony? _harmony;

    public override void Load()
    {
        Logger = Log;

        Logger.LogInfo($"{PluginName} {PluginVersion} loading...");
        try
        {
            _harmony = new Harmony(PluginGuid);
            _harmony.PatchAll();

            Logger.LogInfo("Harmony patches installed");
        }
        catch (Exception exception)
        {
            Logger.LogError(exception);
        }
    }
}