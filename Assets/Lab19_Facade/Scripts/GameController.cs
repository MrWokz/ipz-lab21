using UnityEngine;

namespace Lab19
{
    /// <summary>Клієнт: знає лише про фасад.</summary>
    public class GameController : MonoBehaviour
    {
        private readonly GameFacade game = new GameFacade();
        private readonly BattleFacade battle = new BattleFacade();

        void Start() => game.StartGame();

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) game.ExitGame();
        }

        void OnGUI()
        {
            if (GUI.Button(new Rect(10, 10, 200, 28), "StartGame()")) game.StartGame();
            if (GUI.Button(new Rect(10, 44, 200, 28), "ExitGame() (Escape)")) game.ExitGame();
            if (GUI.Button(new Rect(10, 90, 200, 28), "StartBattle()")) battle.StartBattle();
            if (GUI.Button(new Rect(10, 124, 200, 28), "Attack(30, 10)")) battle.Attack(30, 10);
            if (GUI.Button(new Rect(10, 158, 200, 28), "EndBattle()")) battle.EndBattle();
        }
    }
}
