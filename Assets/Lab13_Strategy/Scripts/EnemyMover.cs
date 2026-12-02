using UnityEngine;

namespace Lab13
{
    /// <summary>Context для ворога: стратегію можна змінити в будь-який момент.</summary>
    public class EnemyMover : MonoBehaviour
    {
        public Transform target;
        private IMovementStrategy strategy = new SlowMovement();

        public string StrategyName => strategy.Name;

        public void SetStrategy(IMovementStrategy newStrategy)
        {
            strategy = newStrategy;
            Debug.Log($"{name}: стратегія руху — {strategy.Name}");
        }

        void Update()
        {
            if (target != null) strategy.Move(transform, target, Time.deltaTime);
        }
    }
}
