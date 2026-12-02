using UnityEngine;

namespace Lab20
{
    /// <summary>Prototype: об'єкт, який уміє створювати власну копію.</summary>
    public abstract class EnemyPrototype
    {
        public string Name;
        public int Health;
        public abstract EnemyPrototype Clone();
    }

    public class Goblin : EnemyPrototype
    {
        public Goblin() { Name = "Goblin"; Health = 100; }
        public override EnemyPrototype Clone() => (EnemyPrototype)MemberwiseClone();
    }

    public class Troll : EnemyPrototype
    {
        public Troll() { Name = "Troll"; Health = 250; }
        public override EnemyPrototype Clone() => (EnemyPrototype)MemberwiseClone();
    }

    public class Orc : EnemyPrototype
    {
        public Orc() { Name = "Orc"; Health = 180; }
        public override EnemyPrototype Clone() => (EnemyPrototype)MemberwiseClone();
    }

    /// <summary>Приклад обмеження MemberwiseClone: поверхове копіювання посилальних полів.</summary>
    public class Squad : EnemyPrototype
    {
        public System.Collections.Generic.List<string> Members = new System.Collections.Generic.List<string> { "A", "B" };

        public Squad() { Name = "Squad"; Health = 0; }

        // Поверхове копіювання: список Members спільний між оригіналом і клоном!
        public override EnemyPrototype Clone() => (EnemyPrototype)MemberwiseClone();

        // Глибоке копіювання: список теж дублюється.
        public Squad DeepClone()
        {
            var copy = (Squad)MemberwiseClone();
            copy.Members = new System.Collections.Generic.List<string>(Members);
            return copy;
        }
    }
}
