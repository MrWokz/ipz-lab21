using System;
using UnityEngine;

namespace Lab12
{
    /// <summary>Видавець події: гравець нічого не знає про UI чи звук, лише повідомляє про зміну здоров'я.</summary>
    public class Player : MonoBehaviour
    {
        public static event Action<int> OnHealthChanged;

        // Самостійна робота: власна подія підбору предмета.
        public static event Action<string> OnItemCollected;

        private int health = 100;
        public int Health => health;

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space)) TakeDamage(10);
            if (Input.GetKeyDown(KeyCode.E)) CollectItem("Coin");
        }

        public void TakeDamage(int amount)
        {
            health = Mathf.Max(0, health - amount);
            OnHealthChanged?.Invoke(health);
        }

        public void CollectItem(string itemName)
        {
            OnItemCollected?.Invoke(itemName);
        }

        void OnGUI()
        {
            if (GUI.Button(new Rect(10, 10, 220, 30), "Отримати шкоду (Space)")) TakeDamage(10);
            if (GUI.Button(new Rect(10, 50, 220, 30), "Підібрати предмет (E)")) CollectItem("Coin");
        }
    }
}
