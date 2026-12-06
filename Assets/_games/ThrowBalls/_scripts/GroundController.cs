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
            instance = default;
        }
    }
}
