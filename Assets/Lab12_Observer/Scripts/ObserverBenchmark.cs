using System;
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Lab12
{
    /// <summary>
    /// Порівняння прямого виклику методу та виклику через подію (делегат).
    /// Різниця вимірюється у мілісекундах на великій кількості ітерацій.
    /// </summary>
    public class ObserverBenchmark : MonoBehaviour
    {
        private const int Iterations = 1_000_000;
        private static event Action<int> OnValue;
        private int sink;

        void Start()
        {
            OnValue += v => sink += v;

            var sw = Stopwatch.StartNew();
            for (int i = 0; i < Iterations; i++) DirectCall(i);
            sw.Stop();
            long direct = sw.ElapsedMilliseconds;

            sw.Restart();
            for (int i = 0; i < Iterations; i++) OnValue?.Invoke(i);
            sw.Stop();
            long viaEvent = sw.ElapsedMilliseconds;

            Debug.Log($"Прямий виклик: {direct} мс, через подію: {viaEvent} мс ({Iterations:N0} ітерацій). " +
                      "Накладні витрати події невеликі, а прямі залежності між класами зникають.");
        }

        void DirectCall(int value) => sink += value;
    }
}
