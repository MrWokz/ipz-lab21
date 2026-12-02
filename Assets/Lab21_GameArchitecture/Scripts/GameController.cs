using System.Collections.Generic;
using UnityEngine;

namespace Lab21
{

    /// <summary>Клієнт: працює тільки з GameFacade.</summary>
    public class GameController : MonoBehaviour
    {
        public Transform player;
        public Enemy[] sceneEnemies;

        private GameFacade game;

        void Start()
        {
            game = new GameFacade(player);
            game.StartGame();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.W)) game.MovePlayer(Vector3.forward);
            if (Input.GetKeyDown(KeyCode.S)) game.MovePlayer(Vector3.back);
            if (Input.GetKeyDown(KeyCode.A)) game.MovePlayer(Vector3.left);
            if (Input.GetKeyDown(KeyCode.D)) game.MovePlayer(Vector3.right);
            if (Input.GetKeyDown(KeyCode.Z)) game.UndoLastAction();
        }

        void OnGUI()
        {
            GUI.Label(new Rect(10, 10, 420, 25), "Дій в історії: " + game.HistoryCount);
            if (GUI.Button(new Rect(10, 40, 200, 28), "SpawnEnemy()")) game.SpawnEnemy();
            if (GUI.Button(new Rect(10, 74, 200, 28), "MovePlayer (вперед, W)")) game.MovePlayer(Vector3.forward);
            if (GUI.Button(new Rect(10, 108, 200, 28), "MovePlayer (вправо, D)")) game.MovePlayer(Vector3.right);
            if (GUI.Button(new Rect(10, 142, 200, 28), "UndoLastAction() (Z)")) game.UndoLastAction();
            GUI.Label(new Rect(10, 180, 420, 25), "Керування: W/A/S/D — рух, Z — скасувати");
        }
    }
}
