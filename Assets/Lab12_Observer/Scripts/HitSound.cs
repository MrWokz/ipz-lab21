using System.Collections.Generic;
using UnityEngine;

namespace Lab12
{
    /// <summary>Підписник №2: "AudioManager" відтворює звук при зменшенні HP.</summary>
    [RequireComponent(typeof(AudioSource))]
    public class HitSound : MonoBehaviour
    {
        private AudioSource source;
        private int lastHealth = 100;

        void Awake()
        {
            source = GetComponent<AudioSource>();
            source.clip = MakeBeep();
        }

        private void OnEnable() => Player.OnHealthChanged += OnHealth;
        private void OnDisable() => Player.OnHealthChanged -= OnHealth;

        void OnHealth(int value)
        {
            if (value < lastHealth)
            {
                source.Play();
                Debug.Log("[Audio] hit sound");
            }
            lastHealth = value;
        }

        static AudioClip MakeBeep()
        {
            const int rate = 44100;
            var data = new float[rate / 5];
            for (int i = 0; i < data.Length; i++)
                data[i] = 0.3f * Mathf.Sin(2f * Mathf.PI * 440f * i / rate) * (1f - (float)i / data.Length);
            var clip = AudioClip.Create("Beep", data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
