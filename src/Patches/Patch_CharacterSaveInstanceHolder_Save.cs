using HarmonyLib;
using OutwardChatCommandsManager.Managers;

namespace OutwardChatCommandsManager.Patches
{
    [HarmonyPatch(typeof(CharacterSaveInstanceHolder), nameof(CharacterSaveInstanceHolder.Save), new[] { typeof(bool), typeof(bool) })]
    public static class Patch_CharacterSaveInstanceHolder_Save
    {
        static bool Prefix()
        {
            if (!SessionSaveState.HasUsedCheat)
                return true;

            SessionSaveState.ReportBlockedSave();
            return false;
        }
    }
}
