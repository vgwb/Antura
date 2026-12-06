using UnityEngine;

namespace Antura.Minigames.ThrowBalls
{
    public class GroundController : MonoBehaviour
    {

        public static GroundController instance;

        void Awake()
        {
            instance = this;
        }

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            // Enter Play Mode without domain reload: reset static state as a fresh domain would
            instance = default;
        }
    }
}
