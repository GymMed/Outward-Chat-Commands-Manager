using HarmonyLib;
using OutwardChatCommandsManager.Managers;

namespace OutwardChatCommandsManager.Patches
{
    [HarmonyPatch(typeof(SaveManager), nameof(SaveManager.Save), new[] { typeof(bool), typeof(bool) })]
    public static class Patch_SaveManager_Save
    {
        static bool Prefix()
        {
            ChatCommandsSerializer.Instance.AutomaticSaveLobbyToXml();
            return true;
        }
    }
}
