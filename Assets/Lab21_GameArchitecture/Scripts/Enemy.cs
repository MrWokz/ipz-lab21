using UnityEngine;

namespace Lab21
{
    public interface IEnemyState
    {
        string Name { get; }
        void Enter(Enemy enemy);
        void Update(Enemy enemy);
        void Exit(Enemy enemy);
    }

    /// <summary>Стан "Патруль": ворог рухається між двома точками, поки гравець далеко.</summary>
    public class PatrolState : IEnemyState
    {
        private Vector3 a, b, target;
        public string Name => "Patrol";

        public void Enter(Enemy enemy)
        {
            a = enemy.transform.position;
            b = a + Vector3.right * 3f;
            target = b;
            enemy.SetColor(Color.green);
        }

        public void Update(Enemy enemy)
        {
            enemy.transform.position = Vector3.MoveTowards(enemy.transform.position, target, 1.5f * Time.deltaTime);
            if (Vector3.Distance(enemy.transform.position, target) < 0.05f)
                target = target == a ? b : a;

            if (enemy.DistanceToPlayer() < enemy.attackRange)
                enemy.SetState(new AttackState());
        }

        public void Exit(Enemy enemy) { }
    }

    /// <summary>Стан "Атака": ворог рухається до гравця й повертається до патрулювання, коли той піде.</summary>
    public class AttackState : IEnemyState
    {
        public string Name => "Attack";

        public void Enter(Enemy enemy) => enemy.SetColor(Color.red);

        public void Update(Enemy enemy)
        {
            if (enemy.player == null) return;
            enemy.transform.position = Vector3.MoveTowards(enemy.transform.position, enemy.player.position, 2.5f * Time.deltaTime);
            if (enemy.DistanceToPlayer() > enemy.attackRange * 1.4f)
                enemy.SetState(new PatrolState());
        }

        public void Exit(Enemy enemy) { }
    }

    /// <summary>Context патерну State.</summary>
    public class Enemy : MonoBehaviour
    {
        public Transform player;
        public float attackRange = 3f;

        private IEnemyState state;
        private Renderer rend;

        public string StateName => state != null ? state.Name : "—";

        void Awake() => rend = GetComponent<Renderer>();

        void Start()
        {
            if (state == null) SetState(new PatrolState());
        }

        void Update() => state?.Update(this);

        public void SetState(IEnemyState next)
        {
            state?.Exit(this);
            Debug.Log($"[{name}] {StateName} -> {next.Name}");
            state = next;
            state.Enter(this);
        }

        public float DistanceToPlayer() => player == null ? float.MaxValue : Vector3.Distance(transform.position, player.position);

        public void SetColor(Color c)
        {
            if (rend != null) rend.material.color = c;
        }
    }

    /// <summary>Factory: єдине місце створення ворогів.</summary>
    public class EnemyFactory
    {
        private int counter;

        public Enemy CreateEnemy(Vector3 position, Transform player)
        {
            counter++;
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Enemy_" + counter;
            go.transform.position = position;
            var enemy = go.AddComponent<Enemy>();
            enemy.player = player;
            return enemy;
        }
    }
}
