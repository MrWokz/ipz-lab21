using UnityEngine;

namespace Lab11
{
    /// <summary>
    /// Конфіг ворога (ScriptableObject). Щоб додати нового ворога, достатньо створити новий asset
    /// (Assets → Create → Lab11 → Enemy Data) і додати його до списку в EnemySpawner — код фабрики не змінюється.
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyData", menuName = "Lab11/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        public string enemyName = "Enemy";
        public GameObject prefab;
    }
}
