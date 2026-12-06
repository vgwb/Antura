using System;

namespace Antura.Core
{
    // Core -> Discover calls, set by Antura.Discover
    public static class DiscoverBridge
    {
        public static Func<string, Antura.Profile.PlayerProfile, bool> InitializeFromLegacyUuid;
        public static Action PrintQuestInfo;
        public static Action QuestEnd;
    }
}
