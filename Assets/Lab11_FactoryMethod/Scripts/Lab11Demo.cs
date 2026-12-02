using UnityEngine;

namespace Lab11
{
    /// <summary>Перевірка фабрики на чистому C# у консолі (без префабів).</summary>
    public class Lab11Demo : MonoBehaviour
    {
        void Start()
        {
            IEnemy enemy = EnemyFactory.CreateEnemy("Troll");
            enemy.Attack();
            EnemyFactory.CreateEnemy("Goblin").Attack();

            try
            {
                EnemyFactory.CreateEnemy("Dragon");
            }
            catch (System.ArgumentException e)
            {
                Debug.Log("Очікувана помилка для невідомого типу: " + e.Message);
            }
        }
    }
}
