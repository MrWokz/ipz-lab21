using UnityEngine;

namespace Lab17
{
    /// <summary>Зміна джерела вводу не змінює логіку гравця.</summary>
    public class PlayerMover : MonoBehaviour
    {
        public float speed = 4f;
        private IInputController input = new OldInputAdapter();

        public void SetInput(IInputController newInput)
        {
            input = newInput;
            Debug.Log("Джерело вводу: " + input.SourceName);
        }

        void Update()
        {
            transform.position += input.GetMoveDirection() * speed * Time.deltaTime;
        }

        void OnGUI()
        {
            GUI.Label(new Rect(10, 10, 400, 25), "Джерело вводу: " + input.SourceName);
            if (GUI.Button(new Rect(10, 40, 220, 28), "Стара система (WASD)")) SetInput(new OldInputAdapter());
            if (GUI.Button(new Rect(235, 40, 220, 28), "Нова система (стрілки)")) SetInput(new ArrowKeysInput());
        }
    }
}
