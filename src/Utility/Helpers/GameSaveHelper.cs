using System;

namespace OutwardChatCommandsManager.Utility.Helpers
{
    public static class GameSaveHelper
    {
        public static bool ForceFullSave()
        {
            try
            {
                SaveManager saveManager = SaveManager.Instance;
                if (saveManager == null || !saveManager.IsInitialized)
                {
                    OCCM.LogMessage("GameSaveHelper@ForceFullSave SaveManager not initialized; skipping pre-cheat save.");
                    return false;
                }

                if (CharacterManager.Instance != null && CharacterManager.Instance.HardcoreDeathTriggered)
                {
                    OCCM.LogMessage("GameSaveHelper@ForceFullSave Hardcore death triggered; skipping pre-cheat save.");
                    return false;
                }

                saveManager.Save(false, true);
                return true;
            }
            catch (Exception ex)
            {
                OCCM.LogMessage($"GameSaveHelper@ForceFullSave failed: {ex.Message}");
                return false;
            }
        }
    }
}
