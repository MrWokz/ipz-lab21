using System.Collections.Generic;
using UnityEngine;

namespace Lab12
{
    /// <summary>Класична реалізація Observer на інтерфейсах (як у методичці).</summary>
    public interface IObserver
    {
        void UpdateData(int score);
    }

    public class ScoreManager
    {
        private readonly List<IObserver> observers = new List<IObserver>();
        private int score;

        public void AddObserver(IObserver observer) => observers.Add(observer);
        public void RemoveObserver(IObserver observer) => observers.Remove(observer);

        public void AddScore(int value)
        {
            score += value;
            NotifyObservers();
        }

        private void NotifyObservers()
        {
            foreach (var obs in observers)
                obs.UpdateData(score);
        }
    }

    public class ScoreUI : IObserver
    {
        public void UpdateData(int score)
        {
            Debug.Log("Score updated: " + score);
        }
    }
}
