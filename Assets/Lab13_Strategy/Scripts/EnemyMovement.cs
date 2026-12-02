using UnityEngine;

namespace Lab13
{
    /// <summary>Самостійна робота: стратегії пересування ворогів.</summary>
    public interface IMovementStrategy
    {
        string Name { get; }
        void Move(Transform self, Transform target, float deltaTime);
    }

    public class SlowMovement : IMovementStrategy
    {
        public string Name => "Повільна";
        public void Move(Transform self, Transform target, float dt)
        {
            self.position = Vector3.MoveTowards(self.position, target.position, 0.8f * dt);
        }
    }

    public class FastMovement : IMovementStrategy
    {
        public string Name => "Швидка";
        public void Move(Transform self, Transform target, float dt)
        {
            self.position = Vector3.MoveTowards(self.position, target.position, 3f * dt);
        }
    }

    /// <summary>Ривками: 0.3 с рух швидко, 0.7 с стоїть.</summary>
    public class DashMovement : IMovementStrategy
    {
        private float timer;
        public string Name => "Ривками";
        public void Move(Transform self, Transform target, float dt)
        {
            timer += dt;
            if (timer % 1f < 0.3f)
                self.position = Vector3.MoveTowards(self.position, target.position, 6f * dt);
        }
    }

}
