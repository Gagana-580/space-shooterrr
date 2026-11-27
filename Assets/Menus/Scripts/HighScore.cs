using UnityEngine;

namespace SpaceShooterMenus
{
    /// <summary>
    /// Best score, saved on this computer with PlayerPrefs.
    /// Shown on the main menu and on the Victory / Game Over screens.
    /// </summary>
    public static class HighScore
    {
        const string Key = "SpaceShooter.HighScore";

        public static int Best => PlayerPrefs.GetInt(Key, 0);

        /// <summary>Saves the score if it beats the best one. Returns true for a new high score.</summary>
        public static bool Submit(int score)
        {
            if (score <= Best) return false;
            PlayerPrefs.SetInt(Key, score);
            PlayerPrefs.Save();
            return true;
        }

        public static void Reset()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }

        public static string Format(int score) => Mathf.Max(0, score).ToString("D6");
    }
}
