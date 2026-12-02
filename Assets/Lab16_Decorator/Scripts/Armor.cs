using UnityEngine;

namespace Lab16
{
    /// <summary>Самостійна робота: система броні на декораторах.</summary>
    public interface IArmor
    {
        int Defense { get; }
        int HealthRegenPerTurn { get; }
        string Description { get; }
    }

    public class BaseArmor : IArmor
    {
        public int Defense => 10;
        public int HealthRegenPerTurn => 0;
        public string Description => "Базова броня";
    }

    public abstract class ArmorDecorator : IArmor
    {
        protected readonly IArmor armor;
        protected ArmorDecorator(IArmor armor) { this.armor = armor; }

        public virtual int Defense => armor.Defense;
        public virtual int HealthRegenPerTurn => armor.HealthRegenPerTurn;
        public virtual string Description => armor.Description;
    }

    public class MagicShieldDecorator : ArmorDecorator
    {
        public MagicShieldDecorator(IArmor armor) : base(armor) { }
        public override int Defense => armor.Defense + 15;
        public override string Description => armor.Description + " + магічний щит";
    }

    public class RegenerationDecorator : ArmorDecorator
    {
        public RegenerationDecorator(IArmor armor) : base(armor) { }
        public override int HealthRegenPerTurn => armor.HealthRegenPerTurn + 3;
        public override string Description => armor.Description + " + відновлення HP";
    }
}
