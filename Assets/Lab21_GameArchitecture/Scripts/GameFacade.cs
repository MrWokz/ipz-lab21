using UnityEngine;

namespace Lab21
{
    /// <summary>
    /// Facade: простий API (StartGame, SpawnEnemy, MovePlayer, UndoLastAction) над GameManager,
    /// EnemyFactory і CommandInvoker. Клієнт не знає про ці класи.
    /// </summary>
    public class GameFacade
    {
        private readonly EnemyFactory factory = new EnemyFactory();
        private readonly CommandInvoker invoker = new CommandInvoker();
        private readonly Transform player;
        private int spawnIndex;

        public int HistoryCount => invoker.Count;

        public GameFacade(Transform player) { this.player = player; }

        public void StartGame() => GameManager.Instance.StartGame();

        public void SpawnEnemy()
        {
            var pos = new Vector3(-5f + spawnIndex * 2.5f, 0.5f, 4f);
            spawnIndex++;
            invoker.ExecuteCommand(new SpawnEnemyCommand(factory, pos, player));
        }

        public void MovePlayer(Vector3 delta) => invoker.ExecuteCommand(new MovePlayerCommand(player, delta));

        public void UndoLastAction()
        {
            string undone = invoker.UndoLast();
            if (undone != null)
            {
                Debug.Log("Undo: " + undone);
                GameManager.Instance.RaiseActionUndone(undone);
            }
        }
    }
}
