namespace Lab09
{
    /// <summary>Самостійна робота: власний Singleton для налаштувань музики.</summary>
    public class MusicSettings
    {
        private static MusicSettings instance;
        public static MusicSettings Instance => instance ??= new MusicSettings();

        private MusicSettings() { }

        public float volume = 0.8f;
        public bool muted;

        public string Describe() => muted ? "Музика вимкнена" : $"Гучність музики: {volume:P0}";
    }
}
