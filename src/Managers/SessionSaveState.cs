using OutwardChatCommandsManager.Utility.Enums;
using OutwardChatCommandsManager.Utility.Helpers;

namespace OutwardChatCommandsManager.Managers
{
    public static class SessionSaveState
    {
        private static bool _hasUsedCheat;
        private static bool _saveBlockNotified;

        public static bool HasUsedCheat { get => _hasUsedCheat; }

        public static void MarkCheatUsed()
        {
            if (_hasUsedCheat)
                return;

            GameSaveHelper.ForceFullSave();
            _hasUsedCheat = true;
            OCCM.LogMessage("SessionSaveState@MarkCheatUsed Session is now unsavable.");
        }

        public static void ReportBlockedSave()
        {
            OCCM.LogMessage("SessionSaveState@ReportBlockedSave Blocked a save attempt because a cheat command was used this session.");

            if (_saveBlockNotified || CharacterManager.Instance == null)
                return;

            _saveBlockNotified = true;
            try
            {
                CharacterHelpers.BroadCastChatMessageToLocalCharacters(
                    "Cheat used: saving is disabled for this session. A pre-cheat save was created - reload it to undo.",
                    ChatLogStatus.Warning);
            }
            catch (System.Exception ex)
            {
                OCCM.LogMessage($"SessionSaveState@ReportBlockedSave Failed to notify player: {ex.Message}");
            }
        }

        public static void ResetSession()
        {
            if (_hasUsedCheat)
                OCCM.LogMessage("SessionSaveState@ResetSession Save block cleared for a new session.");

            _hasUsedCheat = false;
            _saveBlockNotified = false;
        }
    }
}
