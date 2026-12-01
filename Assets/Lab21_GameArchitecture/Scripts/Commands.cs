using System.Collections.Generic;
using UnityEngine;

namespace Lab21
{
    public interface ICommand
    {
        string Description { get; }
        void Execute();
        void Undo();
    }

    public class MovePlayerCommand : ICommand
    {
        private readonly Transform player;
        private readonly Vector3 delta;

        public MovePlayerCommand(Transform player, Vector3 delta)
        {
            this.player = player;
            this.delta = delta;
        }

        public string Description => $"Move player {delta}";
        public void Execute() => player.position += delta;
        public void Undo() => player.position -= delta;
    }

    public class SpawnEnemyCommand : ICommand
    {
        private readonly EnemyFactory factory;
        private readonly Vector3 position;
        private readonly Transform player;
        private Enemy enemy;

        public SpawnEnemyCommand(EnemyFactory factory, Vector3 position, Transform player)
        {
            this.factory = factory;
            this.position = position;
            this.player = player;
        }

        public string Description => "Spawn enemy at " + position;

        public void Execute()
        {
            if (enemy == null) enemy = factory.CreateEnemy(position, player);
            else enemy.gameObject.SetActive(true);
            GameManager.Instance.RaiseEnemySpawned(enemy);
        }

        public void Undo() => enemy.gameObject.SetActive(false);
    }

    public class CommandInvoker
    {
        private readonly Stack<ICommand> history = new Stack<ICommand>();
        public int Count => history.Count;
        public IEnumerable<ICommand> History => history;

        public void ExecuteCommand(ICommand command)
        {
            command.Execute();
            history.Push(command);
        }

        public string UndoLast()
        {
            if (history.Count == 0) return null;
            var cmd = history.Pop();
            cmd.Undo();
            return cmd.Description;
        }
    }
}
