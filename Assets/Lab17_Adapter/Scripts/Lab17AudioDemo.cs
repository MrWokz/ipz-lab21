using UnityEngine;

namespace Lab17
{
    /// <summary>Клієнт працює лише з IAudioPlayer і не знає, яка система звуку під капотом.</summary>
    [RequireComponent(typeof(AudioSource))]
    public class Lab17AudioDemo : MonoBehaviour
    {
        private IAudioPlayer player;
        private string current = "";

        void Start()
        {
            Use(new AudioAdapter(), "Legacy (PlayWav)");
            player.PlaySound("battle_theme.wav");
        }

        void Use(IAudioPlayer p, string label)
        {
            player = p;
            current = label;
        }

        void OnGUI()
        {
            GUI.Label(new Rect(10, 80, 420, 25), "Аудіо-система: " + current);
            if (GUI.Button(new Rect(10, 110, 200, 28), "Legacy (PlayWav)")) Use(new AudioAdapter(), "Legacy (PlayWav)");
            if (GUI.Button(new Rect(215, 110, 200, 28), "FMOD-подібна")) Use(new FmodAdapter(), "FMOD-подібна");
            if (GUI.Button(new Rect(420, 110, 200, 28), "Unity AudioSource")) Use(new UnityAudioAdapter(GetComponent<AudioSource>()), "Unity AudioSource");
            if (GUI.Button(new Rect(10, 145, 610, 28), "Зіграти battle_theme.wav")) player.PlaySound("battle_theme.wav");
        }
    }
}
