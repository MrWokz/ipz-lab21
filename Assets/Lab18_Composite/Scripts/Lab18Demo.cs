using UnityEngine;

namespace Lab18
{
    public class Lab18Demo : MonoBehaviour
    {
        private UiPanel root, settingsPanel;

        void Start()
        {
            // Листки
            var enemy1 = new Enemy();
            var enemy2 = new Enemy();
            var tree1 = new Tree();
            var house = new Building();

            // Проста група
            var group = new Group("Group");
            group.Add(enemy1);
            group.Add(tree1);
            Debug.Log("--- Проста група ---");
            group.Render();

            // Вкладена структура: група всередині іншої групи (рекурсія)
            var village = new Group("Village");
            village.Add(house);
            village.Add(group);          // вкладена група
            var world = new Group("World");
            world.Add(village);
            world.Add(enemy2);
            Debug.Log("--- Вкладена структура ---");
            world.Render();

            // UI-дерево
            settingsPanel = new UiPanel("Settings")
                .Add(new UiLabel("Гучність"))
                .Add(new UiButton("Застосувати"));
            root = new UiPanel("Main menu")
                .Add(new UiButton("Play"))
                .Add(settingsPanel)
                .Add(new UiLabel("v1.0"));
        }

        void OnGUI()
        {
            if (GUI.Button(new Rect(Screen.width - 220, 10, 210, 26), "Show() всього дерева")) root.Show();
            if (GUI.Button(new Rect(Screen.width - 220, 40, 210, 26), "Hide() гілки Settings")) settingsPanel.Hide();
            if (GUI.Button(new Rect(Screen.width - 220, 70, 210, 26), "Show() гілки Settings")) settingsPanel.Show();
            root.Draw(10, 10);
        }
    }
}
