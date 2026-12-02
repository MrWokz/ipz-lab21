using System.Collections.Generic;
using UnityEngine;

namespace Lab20
{
    public class Lab20Demo : MonoBehaviour
    {
        public GameObject enemyPrefab;          // прототип для Instantiate()
        public ArtifactData artifactPrototype;  // ScriptableObject-прототип

        private readonly List<GameObject> spawned = new List<GameObject>();
        private readonly List<EnemyPrototype> army = new List<EnemyPrototype>();
        private int counter;

        void Start()
        {
            // 1. Клонування C#-об'єктів
            var baseGoblin = new Goblin();
            EnemyPrototype goblinCopy = baseGoblin.Clone();
            Debug.Log("Created clone: " + goblinCopy.Name + " HP=" + goblinCopy.Health);
            goblinCopy.Health = 60; // зміна клона не зачіпає оригінал
            Debug.Log($"Оригінал HP={baseGoblin.Health}, клон HP={goblinCopy.Health}");

            // 2. Армія з прототипів
            var prototypes = new List<EnemyPrototype> { new Goblin(), new Troll(), new Orc() };
            for (int i = 0; i < 9; i++)
                army.Add(prototypes[i % prototypes.Count].Clone());
            Debug.Log("Армія: " + army.Count + " клонів");

            // 3. Обмеження: поверхове vs глибоке копіювання
            var squad = new Squad();
            var shallow = (Squad)squad.Clone();
            shallow.Members.Add("C");
            Debug.Log($"Поверхове копіювання: у оригіналі {squad.Members.Count} членів (список спільний)");
            var squad2 = new Squad();
            var deep = squad2.DeepClone();
            deep.Members.Add("C");
            Debug.Log($"Глибоке копіювання: у оригіналі {squad2.Members.Count} членів, у клоні {deep.Members.Count}");

            // 4. Клонування ScriptableObject
            if (artifactPrototype != null)
            {
                var clone = Instantiate(artifactPrototype);
                clone.artifactName = "Sword +1";
                clone.power += 5;
                Debug.Log($"Прототип: {artifactPrototype.artifactName}/{artifactPrototype.power}; клон: {clone.artifactName}/{clone.power}");
            }
        }

        void SpawnEnemy()
        {
            counter++;
            var pos = new Vector3(-4f + (counter % 6) * 1.6f, 0.5f, (counter / 6) * 1.6f);
            var clone = Instantiate(enemyPrefab, pos, Quaternion.identity);
            clone.name = "EnemyClone_" + counter;

            // Модифікація клона після створення: інший колір і розмір
            float scale = Random.Range(0.7f, 1.4f);
            clone.transform.localScale = Vector3.one * scale;
            clone.GetComponent<Renderer>().material.color = Random.ColorHSV(0f, 1f, 0.6f, 1f, 0.7f, 1f);
            spawned.Add(clone);
        }

        void OnGUI()
        {
            GUI.Label(new Rect(10, 10, 320, 25), "Клонів на сцені: " + spawned.Count);
            if (GUI.Button(new Rect(10, 40, 220, 28), "Instantiate(prefab) — клон")) SpawnEnemy();
        }
    }
}
