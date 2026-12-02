using System.Collections.Generic;
using UnityEngine;

namespace Lab12
{
    /// <summary>Демонстрація класичного Observer на інтерфейсах.</summary>
    public class ClassicObserverDemo : MonoBehaviour
    {
        void Start()
        {
            var manager = new ScoreManager();
            manager.AddObserver(new ScoreUI());
            manager.AddScore(10);
            manager.AddScore(5);
        }
    }
}
