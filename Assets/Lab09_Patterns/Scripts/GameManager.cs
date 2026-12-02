namespace Lab09
{
    /// <summary>
    /// Класичний Singleton на чистому C# (без MonoBehaviour): єдиний екземпляр + глобальна точка доступу.
    /// </summary>
    public class GameManager
    {
        private static GameManager instance;

        public static GameManager Instance
        {
            get
            {
                if (instance == null) instance = new GameManager();
                return instance;
            }
        }

        // Приватний конструктор забороняє створювати інші екземпляри через new.
        private GameManager() { }

        public int score;

        public void AddScore(int value) => score += value;
    }
}
