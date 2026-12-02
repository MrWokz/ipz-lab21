using System.Collections.Generic;
using UnityEngine;

namespace Lab21
{
    /// <summary>Спостерігач: UI реагує на події GameManager (підписка в OnEnable/OnDisable).</summary>
    public class UIManager : MonoBehaviour
    {
        private readonly List<string> messages = new List<string>();

        private void OnEnable()
        {
            if (GameManager.Instance == null) return;
            GameManager.Instance.OnGameStarted += ShowStartMessage;
            GameManager.Instance.OnEnemySpawned += ShowSpawn;
            GameManager.Instance.OnActionUndone += ShowUndo;
        }

        private void OnDisable()
        {
            if (GameManager.Instance == null) return;
            GameManager.Instance.OnGameStarted -= ShowStartMessage;
            GameManager.Instance.OnEnemySpawned -= ShowSpawn;
            GameManager.Instance.OnActionUndone -= ShowUndo;
        }

        void ShowStartMessage() => Add("UI: Game Started!");
        void ShowSpawn(Enemy e) => Add("UI: enemy spawned — " + e.name);
        void ShowUndo(string d) => Add("UI: undone — " + d);

        void Add(string text)
        {
            Debug.Log(text);
            messages.Add(text);
        }

        void OnGUI()
        {
            int y = 300;
            for (int i = Mathf.Max(0, messages.Count - 6); i < messages.Count; i++, y += 22)
                GUI.Label(new Rect(10, y, 500, 22), messages[i]);
        }
    }
}
