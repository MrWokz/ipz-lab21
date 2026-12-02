using UnityEngine;

namespace Lab19
{
    /// <summary>Facade: єдиний простий API для запуску та завершення гри.</summary>
    public class GameFacade
    {
        private readonly AudioSystem audio = new AudioSystem();
        private readonly SaveSystem save = new SaveSystem();
        private readonly UISystem ui = new UISystem();
        private readonly AnalyticsSystem analytics = new AnalyticsSystem();

        public void StartGame()
        {
            audio.PlayMusic();
            ui.ShowMainMenu();
            save.LoadGame();
            analytics.TrackEvent("game_started");
            Debug.Log("Game started through Facade");
        }

        public void ExitGame()
        {
            save.SaveGame();
            audio.StopMusic();
            analytics.TrackEvent("game_exited");
            Debug.Log("Game exited through Facade");
        }
    }

    /// <summary>Самостійна робота: фасад бою об'єднує анімацію, звук, обчислення шкоди та UI.</summary>
    public class BattleFacade
    {
        private readonly AnimationSystem animation = new AnimationSystem();
        private readonly BattleSound sound = new BattleSound();
        private readonly DamageCalculator calculator = new DamageCalculator();
        private readonly BattleUI ui = new BattleUI();

        public void StartBattle()
        {
            Debug.Log("--- StartBattle ---");
            ui.ShowBattleHud();
            sound.PlayBattleTheme();
            animation.PlayIdleAnimation();
        }

        public void Attack(int attackPower, int defense)
        {
            animation.PlayAttackAnimation();
            int damage = calculator.Calculate(attackPower, defense);
            sound.PlayHitSound();
            ui.ShowDamage(damage);
        }

        public void EndBattle()
        {
            Debug.Log("--- EndBattle ---");
            sound.StopBattleTheme();
            ui.HideBattleHud();
        }
    }

}
