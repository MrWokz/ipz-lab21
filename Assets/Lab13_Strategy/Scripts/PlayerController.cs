using UnityEngine;

namespace Lab13
{
    /// <summary>Перемикання стратегії атаки під час гри: кнопки або клавіші 1–4, атака — Space.</summary>
    public class PlayerController : MonoBehaviour
    {
        private readonly Player player = new Player();

        void Start()
        {
            player.SetStrategy(new MeleeAttack());
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) player.SetStrategy(new MeleeAttack());
            if (Input.GetKeyDown(KeyCode.Alpha2)) player.SetStrategy(new RangedAttack());
            if (Input.GetKeyDown(KeyCode.Alpha3)) player.SetStrategy(new MagicAttack());
            if (Input.GetKeyDown(KeyCode.Alpha4)) player.SetStrategy(new PoisonAttack());
            if (Input.GetKeyDown(KeyCode.Space)) player.Attack();
        }

        void OnGUI()
        {
            GUI.Label(new Rect(10, 10, 360, 25), "Поточна атака: " + player.CurrentStrategyName);
            if (GUI.Button(new Rect(10, 40, 110, 28), "1 Ближня")) player.SetStrategy(new MeleeAttack());
            if (GUI.Button(new Rect(125, 40, 110, 28), "2 Дальня")) player.SetStrategy(new RangedAttack());
            if (GUI.Button(new Rect(240, 40, 110, 28), "3 Магічна")) player.SetStrategy(new MagicAttack());
            if (GUI.Button(new Rect(355, 40, 110, 28), "4 Отруйна")) player.SetStrategy(new PoisonAttack());
            if (GUI.Button(new Rect(10, 75, 455, 28), "Атакувати (Space)")) player.Attack();
        }
    }
}
