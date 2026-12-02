using UnityEngine;

namespace Lab14
{
    /// <summary>
    /// Самостійна робота: FSM ворога зі станами Patrol, Chase, Attack.
    /// Переходи залежать від дистанції до гравця; Exit() зупиняє/очищує дії попереднього стану.
    /// </summary>
    public class EnemyFSM : MonoBehaviour
    {
        public Transform player;
        public Transform[] patrolPoints;
        public float chaseDistance = 6f;
        public float attackDistance = 1.8f;

        private interface IEnemyState
        {
            string Name { get; }
            void Enter(EnemyFSM e);
            void Update(EnemyFSM e);
            void Exit(EnemyFSM e);
        }

        private class PatrolState : IEnemyState
        {
            private int index;
            public string Name => "Patrol";
            public void Enter(EnemyFSM e) { }
            public void Update(EnemyFSM e)
            {
                if (e.patrolPoints != null && e.patrolPoints.Length > 0)
                {
                    var target = e.patrolPoints[index].position;
                    e.transform.position = Vector3.MoveTowards(e.transform.position, target, 1.5f * Time.deltaTime);
                    if (Vector3.Distance(e.transform.position, target) < 0.1f)
                        index = (index + 1) % e.patrolPoints.Length;
                }
                if (e.Distance() < e.chaseDistance) e.SetState(e.chase);
            }
            public void Exit(EnemyFSM e) => Debug.Log("Patrol: зупинка патрулювання");
        }

        private class ChaseState : IEnemyState
        {
            public string Name => "Chase";
            public void Enter(EnemyFSM e) => e.SetColor(new Color(1f, 0.6f, 0f));
            public void Update(EnemyFSM e)
            {
                e.transform.position = Vector3.MoveTowards(e.transform.position, e.player.position, 3f * Time.deltaTime);
                float d = e.Distance();
                if (d < e.attackDistance) e.SetState(e.attack);
                else if (d > e.chaseDistance * 1.3f) e.SetState(e.patrol);
            }
            public void Exit(EnemyFSM e) => Debug.Log("Chase: переслідування зупинено");
        }

        private class AttackState : IEnemyState
        {
            private float cooldown;
            public string Name => "Attack";
            public void Enter(EnemyFSM e) { e.SetColor(Color.red); cooldown = 0f; }
            public void Update(EnemyFSM e)
            {
                cooldown -= Time.deltaTime;
                if (cooldown <= 0f) { Debug.Log("Enemy hits the player!"); cooldown = 1f; }
                if (e.Distance() > e.attackDistance * 1.2f) e.SetState(e.chase);
            }
            public void Exit(EnemyFSM e) => e.SetColor(Color.white); // очищення візуального ефекту
        }

        private IEnemyState current;
        private PatrolState patrol = new PatrolState();
        private ChaseState chase = new ChaseState();
        private AttackState attack = new AttackState();
        private Renderer rend;

        public string CurrentStateName => current != null ? current.Name : "—";

        void Start()
        {
            rend = GetComponent<Renderer>();
            SetState(patrol);
        }

        void Update() => current.Update(this);

        void SetState(IEnemyState next)
        {
            string from = current != null ? current.Name : "None";
            current?.Exit(this);
            current = next;
            Debug.Log($"[FSM] {name}: {from} -> {current.Name}");
            current.Enter(this);
        }

        float Distance() => player == null ? float.MaxValue : Vector3.Distance(transform.position, player.position);

        void SetColor(Color c)
        {
            if (rend != null) rend.material.color = c;
        }

        void OnGUI()
        {
            GUI.Label(new Rect(Screen.width - 300, 10, 290, 25), "Стан ворога: " + CurrentStateName);
            GUI.Label(new Rect(Screen.width - 300, 35, 290, 25), $"Дистанція до гравця: {Distance():F1}");
        }
    }

}
