using System.Reflection;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using SpaceShooterLevels;

namespace SpaceShooterMenus
{
    /// <summary>
    /// Mission Complete / Game Over screen. GameFlow turns this panel on at the end of the game;
    /// it then fills in the stats: score (read from the team's UIManager), time played, hearts left
    /// or total stars, and the high score line ("NEW HIGH SCORE!" or "BEST 000300").
    /// </summary>
    public class EndGamePanel : MonoBehaviour
    {
        [Tooltip("Tick on the Mission Complete panel: shows the time of the whole mission, and Play Again starts a new mission. " +
                 "Leave off on Game Over: Play Again retries the same level.")]
        public bool missionComplete;

        public TMP_Text scoreValue;
        public TMP_Text timeValue;
        [Tooltip("Optional. Shows hearts left, e.g. 3/4.")]
        public TMP_Text heartsValue;
        [Tooltip("Optional. Shows the stars of the whole mission, e.g. 7 / 9.")]
        public TMP_Text starsValue;
        [Tooltip("Optional. Shows NEW HIGH SCORE! or the best score.")]
        public TMP_Text bestLabel;
        public Color newRecordColor = new Color32(0xFF, 0xD2, 0x4A, 0xFF);
        public Color bestColor = new Color32(0x8E, 0xA0, 0xC8, 0xFF);

        bool submitted;
        bool isNewRecord;

        void OnEnable()
        {
            if (!Application.isPlaying) return;

            UIManager ui = FindFirstObjectByType<UIManager>(FindObjectsInactive.Include);

            int score = ReadScore(ui);
            if (scoreValue != null)
                scoreValue.text = HighScore.Format(score);

            if (!submitted)
            {
                submitted = true;
                isNewRecord = HighScore.Submit(score);
            }
            if (bestLabel != null)
            {
                bestLabel.text = isNewRecord ? "NEW HIGH SCORE!" : "BEST  " + HighScore.Format(HighScore.Best);
                bestLabel.color = isNewRecord ? newRecordColor : bestColor;
            }

            if (timeValue != null)
            {
                float seconds = GameFlow.Instance != null ? GameFlow.Instance.PlayTime : Time.timeSinceLevelLoad;
                if (LevelManager.Instance != null)
                    seconds = missionComplete ? RunProgress.TimeOfFinishedLevels : LevelManager.Instance.LevelTime;
                timeValue.text = FormatTime(seconds);
            }

            if (starsValue != null)
                starsValue.text = RunProgress.TotalStars + " / " + RunProgress.MaxLevels * 3;

            if (heartsValue != null)
            {
                int total = 0, left = 0;
                if (ui != null && ui.healthIcons != null)
                {
                    foreach (GameObject heart in ui.healthIcons)
                    {
                        if (heart == null) continue;
                        total++;
                        if (heart.activeSelf) left++;
                    }
                }
                heartsValue.text = left + "/" + total;
            }
        }

        /// <summary>
        /// Reads the score from the team's UIManager without changing that script:
        /// first its private currentScore field, otherwise the last number in the score text.
        /// </summary>
        public static int ReadScore(UIManager ui)
        {
            if (ui == null) return 0;

            FieldInfo field = typeof(UIManager).GetField("currentScore", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (field != null && field.FieldType == typeof(int)) return (int)field.GetValue(ui);

            if (ui.scoreText != null)
            {
                Match number = Regex.Match(ui.scoreText.text, @"(\d+)\D*$");
                if (number.Success && int.TryParse(number.Groups[1].Value, out int score)) return score;
            }
            return 0;
        }

        public static string FormatTime(float seconds)
        {
            int s = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
        }

        public void PlayAgain()
        {
            if (missionComplete) RunProgress.NewRun();
            if (GameFlow.Instance != null) GameFlow.Instance.PlayAgain();
        }

        public void MainMenu()
        {
            if (GameFlow.Instance != null) GameFlow.Instance.MainMenu();
        }
    }
}
