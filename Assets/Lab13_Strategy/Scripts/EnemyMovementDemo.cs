using UnityEngine;

namespace Lab13
{
    /// <summary>Керування: перемикає стратегію всіх ворогів кнопками.</summary>
    public class EnemyMovementDemo : MonoBehaviour
    {
        public EnemyMover[] enemies;

        void OnGUI()
        {
            GUI.Label(new Rect(Screen.width - 260, 10, 250, 25), "Стратегія руху ворогів:");
            if (GUI.Button(new Rect(Screen.width - 260, 40, 250, 28), "Повільна")) SetAll(new SlowMovement());
            if (GUI.Button(new Rect(Screen.width - 260, 72, 250, 28), "Швидка")) SetAll(new FastMovement());
            if (GUI.Button(new Rect(Screen.width - 260, 104, 250, 28), "Ривками")) SetAll(new DashMovement());
        }

        void SetAll(IMovementStrategy s)
        {
            foreach (var e in enemies) if (e != null) e.SetStrategy(s is DashMovement ? new DashMovement() : s);
        }
    }
}
