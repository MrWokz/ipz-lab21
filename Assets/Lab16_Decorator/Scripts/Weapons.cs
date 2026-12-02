using UnityEngine;

namespace Lab16
{
    /// <summary>Component: базова поведінка зброї.</summary>
    public interface IWeapon
    {
        void Attack();
        int Damage { get; }
    }

    public class BasicSword : IWeapon
    {
        public int Damage => 10;
        public void Attack() => Debug.Log("Sword attack!");
    }

    /// <summary>Decorator: зберігає посилання на обгорнуту зброю і делегує їй виклики.</summary>
    public abstract class WeaponDecorator : IWeapon
    {
        protected readonly IWeapon weapon;
        protected WeaponDecorator(IWeapon weapon) { this.weapon = weapon; }

        public virtual int Damage => weapon.Damage;
        public virtual void Attack() => weapon.Attack();
    }

    public class FireDecorator : WeaponDecorator
    {
        public FireDecorator(IWeapon weapon) : base(weapon) { }
        public override int Damage => weapon.Damage + 5;
        public override void Attack()
        {
            base.Attack();
            Debug.Log("...and adds fire damage!");
        }
    }

    public class IceDecorator : WeaponDecorator
    {
        public IceDecorator(IWeapon weapon) : base(weapon) { }
        public override int Damage => weapon.Damage + 3;
        public override void Attack()
        {
            base.Attack();
            Debug.Log("...and slows the enemy!");
        }
    }

    public class PoisonDecorator : WeaponDecorator
    {
        public PoisonDecorator(IWeapon weapon) : base(weapon) { }
        public override int Damage => weapon.Damage + 2;
        public override void Attack()
        {
            base.Attack();
            Debug.Log("...and poisons the enemy!");
        }
    }
}
