using UnityEngine;

namespace Lab10
{
    /// <summary>
    /// Самостійна робота: SettingsManager зберігає налаштування звуку та графіки у PlayerPrefs.
    /// Має бути Singleton, бо налаштування одні на всю гру, і до них звертаються з багатьох місць.
    /// </summary>
    public class SettingsManager : MonoBehaviour
    {
        public static SettingsManager Instance { get; private set; }

        public float MusicVolume { get; set; } = 0.5f;
        public int QualityLevel { get; set; } = 1;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Load();
        }

        public void Save()
        {
            PlayerPrefs.SetFloat("MusicVolume", MusicVolume);
            PlayerPrefs.SetInt("QualityLevel", QualityLevel);
            PlayerPrefs.Save();
            Debug.Log($"Settings saved: volume={MusicVolume:F2}, quality={QualityLevel}");
        }

        public void Load()
        {
            MusicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
            QualityLevel = PlayerPrefs.GetInt("QualityLevel", 1);
            Debug.Log($"Settings loaded: volume={MusicVolume:F2}, quality={QualityLevel}");
        }
    }
}
