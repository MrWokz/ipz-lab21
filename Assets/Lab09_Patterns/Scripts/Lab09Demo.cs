using UnityEngine;

namespace Lab09
{
    /// <summary>
    /// Демонстрація: Singleton, Observer та порівняння з неструктурованим кодом.
    /// Прикріплюється до порожнього GameObject у сцені Lab09_Patterns.
    /// </summary>
    public class Lab09Demo : MonoBehaviour
    {
        private readonly EventManager events = new EventManager();

        void Start()
        {
            Debug.Log("=== 1. Singleton: GameManager.Instance ===");
            GameManager.Instance.AddScore(10);
            // Інший "скрипт" бачить той самий екземпляр і те саме значення:
            Debug.Log("Score з іншого місця: " + GameManager.Instance.score);
            Debug.Log("Той самий екземпляр? " + ReferenceEquals(GameManager.Instance, GameManager.Instance));

            Debug.Log("=== 2. Observer: EventManager ===");
            events.Subscribe(new ScoreUI());
            events.Subscribe(new ConsoleLogger());
            events.Subscribe(new AchievementSystem());
            PickUpItem(30);
            PickUpItem(70);

            Debug.Log("=== 3. Самостійна: музика як Singleton ===");
            MusicSettings.Instance.volume = 0.5f;
            Debug.Log(MusicSettings.Instance.Describe());

            Debug.Log("=== 4. Без шаблону (для порівняння) ===");
            WithoutPattern();
        }

        void PickUpItem(int points)
        {
            GameManager.Instance.AddScore(points);
            events.Notify("ScoreChanged", GameManager.Instance.score);
        }

        // Те саме без патерну: гравець напряму знає про UI, лог і досягнення.
        // Кожен новий слухач змушує змінювати цей метод.
        void WithoutPattern()
        {
            int score = 0;
            score += 25;
            Debug.Log("[UI] Score: " + score);          // пряма залежність від UI
            Debug.Log("[LOG] score changed: " + score); // пряма залежність від логування
            if (score >= 100) Debug.Log("[ACHIEVEMENT]"); // пряма залежність від досягнень
        }

        void OnGUI()
        {
            GUI.Label(new Rect(10, 10, 400, 25), $"Score (GameManager.Instance): {GameManager.Instance.score}");
            if (GUI.Button(new Rect(10, 40, 200, 30), "Підібрати предмет (+30)"))
                PickUpItem(30);
        }
    }
}
