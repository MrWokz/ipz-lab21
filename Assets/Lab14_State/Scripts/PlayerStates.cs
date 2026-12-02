using UnityEngine;

namespace Lab14
{
    public interface IState
    {
        string Name { get; }
        void Enter();
        void Update();
        void Exit();
    }

    public class IdleState : IState
    {
        public string Name => "Idle";
        public void Enter() => Debug.Log("Enter Idle");
        public void Update() { /* стоїть */ }
        public void Exit() => Debug.Log("Exit Idle");
    }

    public class RunState : IState
    {
        private readonly Transform body;
        public RunState(Transform body) { this.body = body; }

        public string Name => "Run";
        public void Enter() => Debug.Log("Start Running");
        public void Update() => body.Translate(Vector3.forward * 4f * Time.deltaTime);
        public void Exit() => Debug.Log("Stop Running");
    }

    public class JumpState : IState
    {
        private readonly Transform body;
        private float time;
        private readonly float duration = 0.6f;
        private float startY;

        public JumpState(Transform body) { this.body = body; }

        public string Name => "Jump";
        public bool Finished => time >= duration;

        public void Enter()
        {
            Debug.Log("Jump!");
            time = 0f;
            startY = body.position.y;
        }

        public void Update()
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(time / duration);
            var p = body.position;
            p.y = startY + Mathf.Sin(t * Mathf.PI) * 1.5f;
            body.position = p;
        }

        public void Exit()
        {
            var p = body.position;
            p.y = startY;
            body.position = p;
            Debug.Log("Landed");
        }
    }

}
