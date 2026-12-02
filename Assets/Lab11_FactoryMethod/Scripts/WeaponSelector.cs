using UnityEngine;

namespace Lab11
{
    /// <summary>Вибір зброї через кнопки або клавіші 1/2/3.</summary>
    public class WeaponSelector : MonoBehaviour
    {
        private IWeapon current;

        void Start() => Equip(WeaponType.Sword);

        void Equip(WeaponType type)
        {
            current = WeaponFactory.Create(type);
            Debug.Log("Обрано зброю: " + current.Name);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) Equip(WeaponType.Sword);
            if (Input.GetKeyDown(KeyCode.Alpha2)) Equip(WeaponType.Bow);
            if (Input.GetKeyDown(KeyCode.Alpha3)) Equip(WeaponType.MagicOrb);
            if (Input.GetKeyDown(KeyCode.Space)) current.Attack();
        }

        void OnGUI()
        {
            GUI.Label(new Rect(Screen.width - 330, 10, 320, 25), "Зброя: " + current.Name + " (дальність " + current.Range + ")");
            if (GUI.Button(new Rect(Screen.width - 330, 40, 100, 28), "1 Меч")) Equip(WeaponType.Sword);
            if (GUI.Button(new Rect(Screen.width - 225, 40, 100, 28), "2 Лук")) Equip(WeaponType.Bow);
            if (GUI.Button(new Rect(Screen.width - 120, 40, 100, 28), "3 Куля")) Equip(WeaponType.MagicOrb);
            if (GUI.Button(new Rect(Screen.width - 330, 75, 310, 28), "Атакувати (Space)")) current.Attack();
        }
    }
}
