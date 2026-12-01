using System;
using UnityEngine;

namespace Lab21
{
    /// <summary>Singleton + Observer: єдиний центр керування грою, що розсилає події підписникам.</summary>
    [DefaultExecutionOrder(-100)] // Awake менеджера виконується раніше за OnEnable підписників
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public event Action OnGameStarted;
        public event Action<Enemy> OnEnemySpawned;
        public event Action<string> OnActionUndone;

        public bool IsStarted { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void StartGame()
        {
            if (IsStarted) return;
            IsStarted = true;
            Debug.Log("Game started!");
            OnGameStarted?.Invoke();
        }

        public void RaiseEnemySpawned(Enemy enemy) => OnEnemySpawned?.Invoke(enemy);
        public void RaiseActionUndone(string description) => OnActionUndone?.Invoke(description);
    }
}
