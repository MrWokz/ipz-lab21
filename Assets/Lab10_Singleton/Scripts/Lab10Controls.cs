using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lab10
{
    /// <summary>Кнопки (IMGUI), які змінюють і показують Score через GameManager.Instance.</summary>
    public class Lab10Controls : MonoBehaviour
    {
        void OnGUI()
        {
            int score = GameManager.Instance != null ? GameManager.Instance.Score : 0;
            GUI.Label(new Rect(10, 10, 420, 25), "Score: " + score);

            if (GUI.Button(new Rect(10, 40, 220, 30), "+10 очок (GameManager.Instance)"))
                GameManager.Instance.AddScore(10);

            if (GUI.Button(new Rect(10, 80, 220, 30), "Перезапустити сцену"))
                SceneManager.LoadScene(SceneManager.GetActiveScene().name); // дубліката менеджера не з'явиться

            if (GUI.Button(new Rect(10, 120, 220, 30), "Зупинити / запустити музику"))
            {
                if (AudioManager.Instance != null)
                {
                    var src = AudioManager.Instance.GetComponent<AudioSource>();
                    if (src.isPlaying) AudioManager.Instance.StopMusic(); else AudioManager.Instance.PlayMusic();
                }
            }

            if (GUI.Button(new Rect(10, 160, 220, 30), "Зберегти налаштування"))
            {
                SettingsManager.Instance.MusicVolume = Mathf.Clamp01(SettingsManager.Instance.MusicVolume + 0.1f);
                AudioManager.Instance.SetVolume(SettingsManager.Instance.MusicVolume);
                SettingsManager.Instance.Save();
            }

            int managers = FindObjectsByType<GameManager>(FindObjectsSortMode.None).Length;
            GUI.Label(new Rect(10, 200, 420, 25), "Кількість GameManager у сцені: " + managers);
        }
    }
}
