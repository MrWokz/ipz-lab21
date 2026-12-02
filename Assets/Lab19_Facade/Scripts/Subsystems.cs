using UnityEngine;

namespace Lab19
{
    // ---- Підсистеми: кожна відповідає за власне завдання ----
    public class AudioSystem
    {
        public void PlayMusic() => Debug.Log("Playing background music...");
        public void StopMusic() => Debug.Log("Stopping music...");
    }

    public class SaveSystem
    {
        public void SaveGame() => Debug.Log("Game saved!");
        public void LoadGame() => Debug.Log("Game loaded!");
    }

    public class UISystem
    {
        public void ShowMainMenu() => Debug.Log("Main Menu displayed");
    }

    /// <summary>Додана пізніше: підключається до фасаду без змін у коді клієнта.</summary>
    public class AnalyticsSystem
    {
        public void TrackEvent(string name) => Debug.Log("[Analytics] event: " + name);
    }

    // ---- Підсистеми бою (самостійна робота) ----
    public class AnimationSystem
    {
        public void PlayAttackAnimation() => Debug.Log("[Animation] attack animation");
        public void PlayIdleAnimation() => Debug.Log("[Animation] idle animation");
    }

    public class BattleSound
    {
        public void PlayBattleTheme() => Debug.Log("[Sound] battle theme starts");
        public void PlayHitSound() => Debug.Log("[Sound] hit!");
        public void StopBattleTheme() => Debug.Log("[Sound] battle theme stops");
    }

    public class DamageCalculator
    {
        public int Calculate(int attack, int defense) => Mathf.Max(1, attack - defense);
    }

    public class BattleUI
    {
        public void ShowBattleHud() => Debug.Log("[UI] battle HUD shown");
        public void ShowDamage(int damage) => Debug.Log("[UI] damage: " + damage);
        public void HideBattleHud() => Debug.Log("[UI] battle HUD hidden");
    }
}
