using Core.Timeline;
using HarmonyLib;
using PixelCrushers.DialogueSystem;

namespace SaturnAchievementFix.Patches;

[HarmonyPatch(
    typeof(StartDialogueAction),
    nameof(StartDialogueAction.DoAction))]
internal static class EndingAchievementsPatch
{
    [HarmonyPrefix]
    private static void Prefix( StartDialogueAction __instance,  IReadOnlyActionContext __0)
    {
        try
        {
            string conversation = __instance.Conversation;

            if (conversation != "The End")
                return;

            bool isSarcophagusEnding = Lua.IsTrue( "GetTimelineVariableString(\"KeyGameEnd\") == \"Sarcophagus\"");

            if (!isSarcophagusEnding)
                return;

            TriggerEvent( "QUICK_ISSUE_Achivment_Check",  __0);

            TriggerEvent( "CALCULATIONS_ERROR_Achivment_Check",   __0);
        }
        catch (Exception exception)
        {
            Plugin.Logger.LogError(exception);
        }
    }

    private static void TriggerEvent( string eventName,  IReadOnlyActionContext context)
    {
        try
        {
            var action =  new TriggerCustomEventNodeAction(eventName);
            action.DoAction(context);
        }
        catch (Exception exception)
        {
            Plugin.Logger.LogError(exception);
        }
    }
}