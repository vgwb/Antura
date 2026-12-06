using Antura.Core;
using UnityEngine;

namespace Antura.Discover
{
    static class DiscoverBridgeSetup
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        static void Register()
        {
            DiscoverBridge.InitializeFromLegacyUuid = (uuid, legacy) =>
            {
                if (DiscoverAppManager.I == null)
                    return false;
                DiscoverAppManager.I.InitializeFromLegacyUuid(uuid, legacy);
                return true;
            };
            DiscoverBridge.PrintQuestInfo = () => QuestManager.I.PrintDebugInfo();
            DiscoverBridge.QuestEnd = () => QuestManager.I.QuestEnd();
        }
    }
}
