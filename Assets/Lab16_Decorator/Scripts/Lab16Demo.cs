using UnityEngine;

namespace Lab16
{
    /// <summary>
    /// Збирає ланцюжок декораторів: кнопки вмикають/вимикають ефекти, куб змінює колір залежно від ефектів.
    /// </summary>
    public class Lab16Demo : MonoBehaviour
    {
        private bool fire, ice, poison;
        private bool shield, regen;

        private Renderer swordRenderer;

        void Start()
        {
            swordRenderer = GetComponent<Renderer>();

            // Приклад із методички: Sword -> Fire -> Ice
            IWeapon sword = new BasicSword();
            IWeapon fireSword = new FireDecorator(sword);
            IWeapon iceFireSword = new IceDecorator(fireSword);
            iceFireSword.Attack();
            Debug.Log("Загальна шкода iceFireSword: " + iceFireSword.Damage);

            RefreshVisual();
        }

        IWeapon BuildWeapon()
        {
            IWeapon w = new BasicSword();
            if (fire) w = new FireDecorator(w);
            if (ice) w = new IceDecorator(w);
            if (poison) w = new PoisonDecorator(w);
            return w;
        }

        IArmor BuildArmor()
        {
            IArmor a = new BaseArmor();
            if (shield) a = new MagicShieldDecorator(a);
            if (regen) a = new RegenerationDecorator(a);
            return a;
        }

        void RefreshVisual()
        {
            if (swordRenderer == null) return;
            var c = Color.gray;
            if (fire) c = Color.Lerp(c, Color.red, 0.6f);
            if (ice) c = Color.Lerp(c, Color.cyan, 0.6f);
            if (poison) c = Color.Lerp(c, Color.green, 0.6f);
            swordRenderer.material.color = c;
        }

        void OnGUI()
        {
            var weapon = BuildWeapon();
            var armor = BuildArmor();

            GUI.Label(new Rect(10, 10, 420, 25), "Зброя: шкода " + weapon.Damage);
            bool f = GUI.Toggle(new Rect(10, 35, 200, 22), fire, "Вогонь (FireDecorator)");
            bool i = GUI.Toggle(new Rect(10, 58, 200, 22), ice, "Лід (IceDecorator)");
            bool p = GUI.Toggle(new Rect(10, 81, 200, 22), poison, "Отрута (PoisonDecorator)");
            if (f != fire || i != ice || p != poison) { fire = f; ice = i; poison = p; RefreshVisual(); }
            if (GUI.Button(new Rect(10, 108, 200, 28), "Атакувати")) weapon.Attack();

            GUI.Label(new Rect(10, 150, 520, 25), $"Броня: {armor.Description}");
            GUI.Label(new Rect(10, 172, 520, 25), $"Захист {armor.Defense}, відновлення {armor.HealthRegenPerTurn} HP/хід");
            shield = GUI.Toggle(new Rect(10, 198, 240, 22), shield, "Магічний щит");
            regen = GUI.Toggle(new Rect(10, 221, 240, 22), regen, "Відновлення HP");
        }
    }
}
