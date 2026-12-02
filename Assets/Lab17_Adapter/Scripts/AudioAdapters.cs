using UnityEngine;

namespace Lab17
{
    /// <summary>Target: інтерфейс, з яким працює решта гри.</summary>
    public interface IAudioPlayer
    {
        void PlaySound(string file);
    }

    /// <summary>Adaptee №1: несумісна "стара" система.</summary>
    public class LegacySoundSystem
    {
        public void PlayWav(string file) => Debug.Log("Playing WAV file: " + file);
    }

    /// <summary>Adaptee №2: інший API ("FMOD-подібний") з іншими іменами методів та параметрами.</summary>
    public class FmodLikeEngine
    {
        public void TriggerEvent(string path, float volume) =>
            Debug.Log($"[FMOD-like] event:{path}, volume={volume}");
    }

    /// <summary>Adapter для старої системи.</summary>
    public class AudioAdapter : IAudioPlayer
    {
        private readonly LegacySoundSystem legacySystem = new LegacySoundSystem();
        public void PlaySound(string file) => legacySystem.PlayWav(file);
    }

    /// <summary>Самостійна робота: адаптер для іншого аудіо-API.</summary>
    public class FmodAdapter : IAudioPlayer
    {
        private readonly FmodLikeEngine engine = new FmodLikeEngine();
        public void PlaySound(string file) => engine.TriggerEvent("event:/" + System.IO.Path.GetFileNameWithoutExtension(file), 1f);
    }

    /// <summary>Unity AudioSource як третє джерело: генерує короткий тон замість зовнішнього файлу.</summary>
    public class UnityAudioAdapter : IAudioPlayer
    {
        private readonly AudioSource source;
        public UnityAudioAdapter(AudioSource source) { this.source = source; }

        public void PlaySound(string file)
        {
            const int rate = 44100;
            var data = new float[rate / 4];
            for (int i = 0; i < data.Length; i++)
                data[i] = 0.25f * Mathf.Sin(2f * Mathf.PI * 523f * i / rate) * (1f - (float)i / data.Length);
            var clip = AudioClip.Create(file, data.Length, 1, rate, false);
            clip.SetData(data, 0);
            source.PlayOneShot(clip);
            Debug.Log("[UnityAudio] " + file);
        }
    }
}
