using System.Collections;
using UnityEngine;

namespace Antura
{
    /// <summary>
    /// Independent coroutine runner, accessed by MonoBehaviourExtensions in case we request an independent coroutine
    /// </summary>
    public class CoroutineRunner : MonoBehaviour
    {
        static CoroutineRunner I;

        // lazy: survives Play Mode without domain reload
        static CoroutineRunner Get()
        {
            if (I == null)
            {
                GameObject go = new GameObject("CoroutineRunner");
                I = go.AddComponent<CoroutineRunner>();
                DontDestroyOnLoad(go);
            }
            return I;
        }

        #region Public Methods
        
        public static void CancelCoroutine(ref Coroutine coroutine)
        {
            if (I == null)
            {
                coroutine = null;
                return;
            }
            I.CancelCoroutine(ref coroutine);
        }

        public static void RestartCoroutine(ref Coroutine coroutine, IEnumerator coroutineMethod)
        {
            Get().RestartCoroutine(ref coroutine, coroutineMethod);
        }
        
        public static void FireCoroutine(IEnumerator coroutineMethod)
        {
            Get().StartCoroutine(coroutineMethod);
        }

        #endregion

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            I = default;
        }
    }
}