using UnityEngine;

namespace Antura.Minigames.MixedLetters
{
    public class Constants
    {
        public static readonly float PPU = 100;
        public static readonly float DROP_ZONE_WIDTH = 1.2f;
        public static readonly float DROP_ZONE_HEIGHT = 1.2f;
        public static Vector3 GRAVITY = new Vector3(0, -40f, 0);

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            GRAVITY = new Vector3(0, -40f, 0);
        }
    }
}

