using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using SpaceShooterLevels;

namespace SpaceShooterMenus
{
    /// <summary>Main menu: Play, How to Play, Settings, Credits, Quit, and the high score line.</summary>
    public class MainMenuController : MonoBehaviour
    {
        public string gameScene = "SampleScene";

        [Header("Panels")]
        public GameObject mainPanel;
        public GameObject howToPlayPanel;
        public GameObject settingsPanel;
        public GameObject creditsPanel;

        [Header("High score")]
        public TMP_Text highScoreText;

        void Start()
        {
            Time.timeScale = 1f;
            ShowMain();
        }

        void Update()
        {
            // Esc goes back from any sub-screen to the main buttons
            if (Input.GetKeyDown(KeyCode.Escape) && (mainPanel == null || !mainPanel.activeSelf))
                ShowMain();
        }

        public void Play()
        {
            Time.timeScale = 1f;
            RunProgress.NewRun(); // new mission from Level 1
            SoundManager.Instance?.PlayStartMenu();
            SceneManager.LoadScene(gameScene);
        }

        public void OpenHowToPlay() => Show(howToPlayPanel);
        public void CloseHowToPlay() => ShowMain();

        public void OpenSettings() => Show(settingsPanel);
        public void CloseSettings() => ShowMain();

        public void OpenCredits() => Show(creditsPanel);
        public void CloseCredits() => ShowMain();

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void ShowMain()
        {
            Show(mainPanel);
            RefreshHighScore();
        }

        void Show(GameObject panel)
        {
            SetActive(mainPanel, panel == mainPanel);
            SetActive(howToPlayPanel, panel == howToPlayPanel);
            SetActive(settingsPanel, panel == settingsPanel);
            SetActive(creditsPanel, panel == creditsPanel);
        }

        public void RefreshHighScore()
        {
            if (highScoreText != null) highScoreText.text = "HIGH SCORE  " + HighScore.Format(HighScore.Best);
        }

        static void SetActive(GameObject go, bool on)
        {
            if (go != null && go.activeSelf != on) go.SetActive(on);
        }
    }
}
