using System.Collections.Generic;
using UnityEngine;

namespace Lab09
{
    /// <summary>Спостерігач: отримує повідомлення про події.</summary>
    public interface ISubscriber
    {
        void UpdateUI(string eventName, int value);
    }

    /// <summary>Видавець: тримає список підписників і розсилає їм повідомлення.</summary>
    public class EventManager
    {
        private readonly List<ISubscriber> subscribers = new List<ISubscriber>();

        public void Subscribe(ISubscriber subscriber) => subscribers.Add(subscriber);
        public void Unsubscribe(ISubscriber subscriber) => subscribers.Remove(subscriber);

        public void Notify(string eventName, int value)
        {
            foreach (var s in subscribers)
                s.UpdateUI(eventName, value);
        }
    }

    public class ScoreUI : ISubscriber
    {
        public void UpdateUI(string eventName, int value)
        {
            Debug.Log($"[UI] {eventName}: {value}");
        }
    }

    public class ConsoleLogger : ISubscriber
    {
        public void UpdateUI(string eventName, int value)
        {
            Debug.Log($"[LOG] подія '{eventName}', значення {value}");
        }
    }

    /// <summary>Самостійна робота: спрощена система досягнень на основі Observer.</summary>
    public class AchievementSystem : ISubscriber
    {
        private bool firstScore, hundredPoints;

        public void UpdateUI(string eventName, int value)
        {
            if (eventName != "ScoreChanged") return;

            if (!firstScore && value > 0)
            {
                firstScore = true;
                Debug.Log("[ACHIEVEMENT] Перші очки!");
            }
            if (!hundredPoints && value >= 100)
            {
                hundredPoints = true;
                Debug.Log("[ACHIEVEMENT] 100 очок!");
            }
        }
    }
}
