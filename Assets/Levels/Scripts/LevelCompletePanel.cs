using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SpaceShooterMenus;

namespace SpaceShooterLevels
{
    /// <summary>
    /// "LEVEL COMPLETE" screen between levels: level name, 1-3 stars, score, time and hearts left.
    /// 3 stars = no heart lost, 2 stars = 1 or 2 hearts lost, 1 star = level finished.
    /// Put this on the panel object (it starts hidden).
    /// </summary>
    public class LevelCompletePanel : MonoBehaviour
    {
        public TMP_Text kickerText;
        public Image[] stars = new Image[3];
        public TMP_Text captionText;
        public TMP_Text scoreValue;
        public TMP_Text timeValue;
        public TMP_Text heartsValue;
        public Color earnedColor = new Color32(0xFF, 0xD2, 0x4A, 0xFF);
        public Color missingColor = new Color32(0x3A, 0x4A, 0x7A, 0xFF);

        public void Show(int levelNumber, string levelName, int starCount, int heartsLost,
                         int score, float seconds, int heartsLeft, int heartsTotal)
        {
            if (kickerText != null) kickerText.text = "LEVEL " + levelNumber + " · " + levelName;
            for (int i = 0; i < stars.Length; i++)
                if (stars[i] != null) stars[i].color = i < starCount ? earnedColor : missingColor;

            if (captionText != null)
            {
                captionText.text = heartsLost == 0
                    ? "NO HEARTS LOST - PERFECT!"
                    : "LOST " + heartsLost + (heartsLost == 1 ? " HEART" : " HEARTS") + ". NO HEARTS LOST = 3 STARS";
            }
            if (scoreValue != null) scoreValue.text = HighScore.Format(score);
            if (timeValue != null) timeValue.text = EndGamePanel.FormatTime(seconds);
            if (heartsValue != null) heartsValue.text = heartsLeft + "/" + heartsTotal;

            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        // Buttons
        public void Continue()
        {
            if (LevelManager.Instance != null) LevelManager.Instance.ShowUpgrades();
        }

        public void MainMenu()
        {
            if (GameFlow.Instance != null) GameFlow.Instance.MainMenu();
        }
    }
}
