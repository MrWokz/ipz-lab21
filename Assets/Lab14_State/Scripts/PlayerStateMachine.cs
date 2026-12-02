using UnityEngine;

namespace Lab14
{
    /// <summary>Context: гравець змінює поведінку залежно від поточного стану.</summary>
    public class PlayerStateMachine : MonoBehaviour
    {
        private IState currentState;
        private IdleState idle;
        private RunState run;
        private JumpState jump;

        public string CurrentStateName => currentState != null ? currentState.Name : "—";

        void Start()
        {
            idle = new IdleState();
            run = new RunState(transform);
            jump = new JumpState(transform);
            SetState(idle);
        }

        public void SetState(IState newState)
        {
            currentState?.Exit();
            currentState = newState;
            currentState.Enter();
        }

        void Update()
        {
            // Користувацький ввід змінює стан.
            if (currentState != jump)
            {
                if (Input.GetKeyDown(KeyCode.Space)) SetState(jump);
                else if (Input.GetKey(KeyCode.W)) { if (currentState != run) SetState(run); }
                else if (currentState != idle) SetState(idle);
            }
            else if (jump.Finished)
            {
                SetState(Input.GetKey(KeyCode.W) ? (IState)run : idle);
            }

            currentState.Update();
        }

        void OnGUI()
        {
            GUI.Label(new Rect(10, 10, 360, 25), "Поточний стан: " + CurrentStateName);
            GUI.Label(new Rect(10, 35, 360, 25), "W — бігти, Space — стрибнути");
            if (GUI.Button(new Rect(10, 65, 100, 28), "Idle")) SetState(idle);
            if (GUI.Button(new Rect(115, 65, 100, 28), "Run")) SetState(run);
            if (GUI.Button(new Rect(220, 65, 100, 28), "Jump")) SetState(jump);
        }
    }
}
