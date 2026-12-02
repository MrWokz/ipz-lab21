using System.Collections.Generic;
using UnityEngine;

namespace Lab11
{
    /// <summary>
    /// Фабричний метод для Unity: CreateEnemy(string) повертає GameObject за назвою типу.
    /// Базова версія — switch за префабами, розширена — пошук серед EnemyData (ScriptableObject).
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        public GameObject goblinPrefab;
        public GameObject trollPrefab;

        [Tooltip("Додаткові вороги без змін у коді: достатньо додати новий EnemyData")]
        public List<EnemyData> extraEnemies = new List<EnemyData>();

        private int spawned;

        public GameObject CreateEnemy(string type)
        {
            GameObject prefab = null;
            switch (type)
            {
                case "Goblin": prefab = goblinPrefab; break;
                case "Troll": prefab = trollPrefab; break;
                default:
                    foreach (var data in extraEnemies)
                        if (data != null && data.enemyName == type) prefab = data.prefab;
                    break;
            }

            if (prefab == null)
            {
                Debug.LogWarning("Unknown enemy type: " + type);
                return null;
            }

            var position = new Vector3(-4f + (spawned % 5) * 2f, 0.5f, (spawned / 5) * 2f);
            spawned++;
            var enemy = Instantiate(prefab, position, Quaternion.identity);
            enemy.name = type + "_" + spawned;
            Debug.Log("Spawned " + enemy.name);
            return enemy;
        }

        void OnGUI()
        {
            GUI.Label(new Rect(10, 10, 300, 25), "Створено ворогів: " + spawned);
            if (GUI.Button(new Rect(10, 40, 160, 30), "Spawn Goblin")) CreateEnemy("Goblin");
            if (GUI.Button(new Rect(10, 80, 160, 30), "Spawn Troll")) CreateEnemy("Troll");

            int y = 120;
            foreach (var data in extraEnemies)
            {
                if (data == null) continue;
                if (GUI.Button(new Rect(10, y, 160, 30), "Spawn " + data.enemyName)) CreateEnemy(data.enemyName);
                y += 40;
            }
        }
    }
}
