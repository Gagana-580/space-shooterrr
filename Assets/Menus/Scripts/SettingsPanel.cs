using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShooterMenus
{
    /// <summary>
    /// Settings screen on the main menu: sound volume, fullscreen on/off, reset high score.
    /// </summary>
    public class SettingsPanel : MonoBehaviour
    {
        public Slider volumeSlider;
        public TMP_Text volumeValue;
        public TMP_Text fullscreenLabel;
        public TMP_Text resetLabel;

        const string ResetText = "RESET HIGH SCORE";
        const string ResetDoneText = "HIGH SCORE CLEARED";

        void Awake()
        {
            if (volumeSlider != null)
            {
                volumeSlider.minValue = 0f;
                volumeSlider.maxValue = 100f;
                volumeSlider.wholeNumbers = false; // arrow keys move it in 10% steps
                volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            }
        }

        void OnEnable()
        {
            if (volumeSlider != null) volumeSlider.SetValueWithoutNotify(GameSettings.Volume * 100f);
            ShowVolume(GameSettings.Volume);
            ShowFullscreen(GameSettings.Fullscreen);
            if (resetLabel != null) resetLabel.text = ResetText;
        }

        void OnVolumeChanged(float percent)
        {
            GameSettings.Volume = percent / 100f;
            ShowVolume(GameSettings.Volume);
        }

        public void ToggleFullscreen()
        {
            bool on = !GameSettings.Fullscreen;
            GameSettings.Fullscreen = on;
            ShowFullscreen(on);
        }

        public void ResetHighScore()
        {
            HighScore.Reset();
            if (resetLabel != null) resetLabel.text = ResetDoneText;
        }

        void ShowVolume(float volume)
        {
            if (volumeValue != null) volumeValue.text = Mathf.RoundToInt(volume * 100f) + "%";
        }

        void ShowFullscreen(bool on)
        {
            if (fullscreenLabel != null) fullscreenLabel.text = on ? "FULLSCREEN: ON" : "FULLSCREEN: OFF";
        }
    }
}
