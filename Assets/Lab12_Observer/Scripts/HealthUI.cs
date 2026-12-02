using System.Collections.Generic;
using UnityEngine;

namespace Lab12
{
    /// <summary>Підписник №1: інтерфейс показує здоров'я. Підписка в OnEnable, відписка в OnDisable.</summary>
    public class HealthUI : MonoBehaviour
    {
        private int shown = 100;

        private void OnEnable() => Player.OnHealthChanged += UpdateHealth;
        private void OnDisable() => Player.OnHealthChanged -= UpdateHealth; // без відписки — витоки та помилки

        void UpdateHealth(int value)
        {
            shown = value;
            Debug.Log("Player health: " + value);
        }

        void OnGUI()
        {
            GUI.Label(new Rect(10, 90, 300, 25), "HP: " + shown);
            GUI.Box(new Rect(10, 115, 200, 18), "");
            GUI.Box(new Rect(10, 115, 2f * shown, 18), "");
        }
    }
}
