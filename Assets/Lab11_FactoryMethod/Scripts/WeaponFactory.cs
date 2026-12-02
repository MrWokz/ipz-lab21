using UnityEngine;

namespace Lab11
{
    public enum WeaponType { Sword, Bow, MagicOrb }

    /// <summary>Самостійна робота: загальний інтерфейс зброї з унікальною поведінкою кожного типу.</summary>
    public interface IWeapon
    {
        string Name { get; }
        int Damage { get; }
        float Range { get; }
        void Attack();
    }

    public class Sword : IWeapon
    {
        public string Name => "Меч";
        public int Damage => 25;
        public float Range => 1.5f;
        public void Attack() => Debug.Log($"{Name}: ближній удар! Шкода {Damage}, дальність {Range}");
    }

    public class Bow : IWeapon
    {
        public string Name => "Лук";
        public int Damage => 18;
        public float Range => 15f;
        public void Attack() => Debug.Log($"{Name}: постріл стрілою! Шкода {Damage}, дальність {Range}");
    }

    public class MagicOrb : IWeapon
    {
        public string Name => "Магічна куля";
        public int Damage => 40;
        public float Range => 8f;
        public void Attack() => Debug.Log($"{Name}: спалах вогню (ефект горіння)! Шкода {Damage}, дальність {Range}");
    }

    public static class WeaponFactory
    {
        public static IWeapon Create(WeaponType type)
        {
            switch (type)
            {
                case WeaponType.Sword: return new Sword();
                case WeaponType.Bow: return new Bow();
                case WeaponType.MagicOrb: return new MagicOrb();
                default: throw new System.ArgumentOutOfRangeException(nameof(type));
            }
        }
    }

}
