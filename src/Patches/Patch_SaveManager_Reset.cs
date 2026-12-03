using HarmonyLib;
using OutwardChatCommandsManager.Managers;

namespace OutwardChatCommandsManager.Patches
{
    [HarmonyPatch(typeof(SaveManager), nameof(SaveManager.Reset))]
    public static class Patch_SaveManager_Reset
    {
        static void Postfix()
        {
            SessionSaveState.ResetSession();
        }
    }
}
