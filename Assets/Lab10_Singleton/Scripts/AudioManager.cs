using UnityEngine;

namespace Lab10
{
    /// <summary>Другий Singleton із тією самою логікою: відтворює фонову музику (згенерований тон).</summary>
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private AudioSource source;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            source = GetComponent<AudioSource>();
            source.loop = true;
            source.volume = SettingsManager.Instance != null ? SettingsManager.Instance.MusicVolume : 0.5f;
            source.clip = CreateTone(220f, 2f); // без зовнішніх аудіофайлів
        }

        private void Start()
        {
            PlayMusic();
        }

        public void PlayMusic()
        {
            if (!source.isPlaying) source.Play();
            Debug.Log("AudioManager: фонова музика грає");
        }

        public void StopMusic() => source.Stop();

        public void SetVolume(float volume) => source.volume = volume;

        private static AudioClip CreateTone(float frequency, float seconds)
        {
            const int sampleRate = 44100;
            int samples = (int)(sampleRate * seconds);
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
                data[i] = 0.2f * Mathf.Sin(2f * Mathf.PI * frequency * i / sampleRate);

            var clip = AudioClip.Create("Tone", samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
