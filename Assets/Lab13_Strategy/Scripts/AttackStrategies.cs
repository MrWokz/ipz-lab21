using UnityEngine;

namespace Lab13
{
    /// <summary>Strategy: спільний інтерфейс для різних способів атаки.</summary>
    public interface IAttackStrategy
    {
        string Name { get; }
        void Attack();
    }

    public class MeleeAttack : IAttackStrategy
    {
        public string Name => "Ближня";
        public void Attack() => Debug.Log("Player attacks with sword!");
    }

    public class RangedAttack : IAttackStrategy
    {
        public string Name => "Дальня";
        public void Attack() => Debug.Log("Player shoots an arrow!");
    }

    public class MagicAttack : IAttackStrategy
    {
        public string Name => "Магічна";
        public void Attack() => Debug.Log("Player casts a fireball!");
    }

    /// <summary>
    /// Нову атаку можна додати без змін у Player — достатньо реалізувати інтерфейс.
    /// </summary>
    public class PoisonAttack : IAttackStrategy
    {
        public string Name => "Отруйна";
        public void Attack() => Debug.Log("Player throws a poison flask!");
    }

    /// <summary>Context: використовує стратегію, але не знає її деталей.</summary>
    public class Player
    {
        private IAttackStrategy attackStrategy;

        public string CurrentStrategyName => attackStrategy != null ? attackStrategy.Name : "—";

        public void SetStrategy(IAttackStrategy strategy)
        {
            attackStrategy = strategy;
            Debug.Log("Обрана атака: " + strategy.Name);
        }

        public void Attack()
        {
            attackStrategy?.Attack();
        }
    }
}
