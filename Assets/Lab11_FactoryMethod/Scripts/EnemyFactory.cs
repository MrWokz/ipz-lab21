using System;
using UnityEngine;

namespace Lab11
{
    public interface IEnemy
    {
        void Attack();
    }

    public class Goblin : IEnemy
    {
        public void Attack() => Debug.Log("Goblin attacks!");
    }

    public class Troll : IEnemy
    {
        public void Attack() => Debug.Log("Troll smashes!");
    }

    /// <summary>Фабрика на чистому C#: клієнт не викликає new Goblin()/new Troll() напряму.</summary>
    public static class EnemyFactory
    {
        public static IEnemy CreateEnemy(string type)
        {
            switch (type)
            {
                case "Goblin": return new Goblin();
                case "Troll": return new Troll();
                default: throw new ArgumentException("Unknown type: " + type);
            }
        }
    }
}
