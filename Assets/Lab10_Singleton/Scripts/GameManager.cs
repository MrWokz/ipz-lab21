using UnityEngine;

namespace Lab10
{
    /// <summary>Singleton для Unity: єдиний GameManager, що переживає перезавантаження сцен.</summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public int Score { get; private set; }

        private void Awake()
        {
            // Якщо екземпляр уже існує (наприклад, після перезавантаження сцени) — знищуємо дублікат.
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void AddScore(int value)
        {
            Score += value;
            Debug.Log("Score = " + Score);
        }
    }
}
