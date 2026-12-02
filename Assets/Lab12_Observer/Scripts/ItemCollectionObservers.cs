using System.Collections.Generic;
using UnityEngine;

namespace Lab12
{
    /// <summary>Самостійна робота: система підбору предметів — UI, звук, статистика + лог усіх подій.</summary>
    public class ItemCollectionObservers : MonoBehaviour
    {
        private int collected;
        private readonly List<string> eventLog = new List<string>();

        private void OnEnable()
        {
            Player.OnItemCollected += ShowInUI;
            Player.OnItemCollected += PlaySound;
            Player.OnItemCollected += CountStatistics;
            Player.OnHealthChanged += LogHealth;
            Player.OnItemCollected += LogItem;
        }

        private void OnDisable()
        {
            Player.OnItemCollected -= ShowInUI;
            Player.OnItemCollected -= PlaySound;
            Player.OnItemCollected -= CountStatistics;
            Player.OnHealthChanged -= LogHealth;
            Player.OnItemCollected -= LogItem;
        }

        void ShowInUI(string item) => Debug.Log("[UI] Picked up: " + item);
        void PlaySound(string item) => Debug.Log("[Audio] pickup sound");
        void CountStatistics(string item) => collected++;
        void LogHealth(int hp) => Log("OnHealthChanged -> " + hp);
        void LogItem(string item) => Log("OnItemCollected -> " + item);

        void Log(string message)
        {
            eventLog.Add($"[{Time.time:F1}s] {message}");
            Debug.Log("[EventLog] " + message);
        }

        void OnGUI()
        {
            GUI.Label(new Rect(10, 145, 300, 25), "Зібрано предметів: " + collected);
            int y = 170;
            for (int i = Mathf.Max(0, eventLog.Count - 6); i < eventLog.Count; i++, y += 20)
                GUI.Label(new Rect(10, y, 400, 22), eventLog[i]);
        }
    }
}
