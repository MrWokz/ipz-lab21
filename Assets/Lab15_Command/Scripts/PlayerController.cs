using System.Collections.Generic;
using UnityEngine;

namespace Lab15
{
    /// <summary>
    /// W/S — рух вперед/назад, Z — Undo, Y — Redo. Кнопки: видалення куба, малювання лінії, історія дій.
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        public GameObject deletableObject;

        private readonly CommandInvoker invoker = new CommandInvoker();
        private int strokeCounter;
        private bool showHistory = true;

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.W)) invoker.ExecuteCommand(new MoveCommand(transform, Vector3.forward));
            if (Input.GetKeyDown(KeyCode.S)) invoker.ExecuteCommand(new MoveCommand(transform, Vector3.back));
            if (Input.GetKeyDown(KeyCode.Z)) invoker.UndoLast();
            if (Input.GetKeyDown(KeyCode.Y)) invoker.RedoLast();
        }

        void DrawStroke()
        {
            strokeCounter++;
            var go = new GameObject("Stroke_" + strokeCounter);
            var lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.widthMultiplier = 0.08f;
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = lr.endColor = Color.HSVToRGB((strokeCounter * 0.17f) % 1f, 0.8f, 1f);

            float x = -4f + strokeCounter * 0.5f;
            lr.positionCount = 4;
            lr.SetPosition(0, new Vector3(x, 0.1f, 3f));
            lr.SetPosition(1, new Vector3(x + 0.6f, 0.1f, 4f));
            lr.SetPosition(2, new Vector3(x - 0.3f, 0.1f, 5f));
            lr.SetPosition(3, new Vector3(x + 0.5f, 0.1f, 6f));

            go.SetActive(false);
            invoker.ExecuteCommand(new DrawStrokeCommand(go));
        }

        void OnGUI()
        {
            GUI.Label(new Rect(10, 10, 420, 25), $"Позиція гравця: {transform.position}  | Команд в історії: {invoker.Count}");
            if (GUI.Button(new Rect(10, 40, 110, 28), "Вперед (W)")) invoker.ExecuteCommand(new MoveCommand(transform, Vector3.forward));
            if (GUI.Button(new Rect(125, 40, 110, 28), "Назад (S)")) invoker.ExecuteCommand(new MoveCommand(transform, Vector3.back));
            if (GUI.Button(new Rect(240, 40, 110, 28), "Undo (Z)")) invoker.UndoLast();
            if (GUI.Button(new Rect(355, 40, 110, 28), "Redo (Y)")) invoker.RedoLast();
            if (GUI.Button(new Rect(10, 75, 160, 28), "Видалити куб")) { if (deletableObject != null) invoker.ExecuteCommand(new DeleteCommand(deletableObject)); }
            if (GUI.Button(new Rect(175, 75, 160, 28), "Намалювати лінію")) DrawStroke();
            if (GUI.Button(new Rect(340, 75, 125, 28), "Очистити історію")) invoker.ClearHistory();
            showHistory = GUI.Toggle(new Rect(10, 108, 200, 22), showHistory, "Меню «Історія дій»");

            if (showHistory)
            {
                int y = 132;
                GUI.Box(new Rect(10, y - 4, 330, 22 * Mathf.Max(1, Mathf.Min(invoker.Count, 10)) + 8), "");
                int i = invoker.Count;
                foreach (var cmd in invoker.History)
                {
                    if (y > 132 + 22 * 10) break;
                    GUI.Label(new Rect(16, y, 320, 22), $"{i--}. {cmd.Description}");
                    y += 22;
                }
            }
        }
    }
}
