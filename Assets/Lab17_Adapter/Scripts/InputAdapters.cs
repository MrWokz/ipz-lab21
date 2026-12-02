using UnityEngine;

namespace Lab17
{
    /// <summary>Target: гра отримує напрям руху лише через цей інтерфейс.</summary>
    public interface IInputController
    {
        string SourceName { get; }
        Vector3 GetMoveDirection();
    }

    /// <summary>Adaptee: "стара" система вводу з іншим інтерфейсом (методи Is…Pressed).</summary>
    public class OldInputSystem
    {
        public bool IsForwardPressed() => Input.GetKey(KeyCode.W);
        public bool IsBackPressed() => Input.GetKey(KeyCode.S);
        public bool IsLeftPressed() => Input.GetKey(KeyCode.A);
        public bool IsRightPressed() => Input.GetKey(KeyCode.D);
    }

    /// <summary>Adapter: перетворює виклики OldInputSystem на IInputController.</summary>
    public class OldInputAdapter : IInputController
    {
        private readonly OldInputSystem old = new OldInputSystem();

        public string SourceName => "Стара система (WASD)";

        public Vector3 GetMoveDirection()
        {
            var dir = Vector3.zero;
            if (old.IsForwardPressed()) dir += Vector3.forward;
            if (old.IsBackPressed()) dir += Vector3.back;
            if (old.IsLeftPressed()) dir += Vector3.left;
            if (old.IsRightPressed()) dir += Vector3.right;
            return dir.normalized;
        }
    }

    /// <summary>Друге джерело вводу (імітація геймпада на стрілках) — реалізує IInputController напряму.</summary>
    public class ArrowKeysInput : IInputController
    {
        public string SourceName => "Нова система (стрілки / вісі)";

        public Vector3 GetMoveDirection()
        {
            var dir = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            return dir.normalized;
        }
    }

}
