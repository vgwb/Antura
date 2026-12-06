using Antura.Audio;
using Antura.Minigames;
using Antura.Language;

namespace Antura.Discover
{
    public static class AudioManagerExtensions
    {
        public static IAudioSource PlayWord(this AudioManager audioManager, WordData data, bool exclusive = true, LanguageUse use = LanguageUse.Learning, System.Action callback = null, bool clearPreviousCallback = false)
        {
            return audioManager.PlayWord(data.Id, exclusive, use, callback, clearPreviousCallback);
        }
    }
}
