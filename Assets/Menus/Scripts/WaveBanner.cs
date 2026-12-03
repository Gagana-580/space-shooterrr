using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace SpaceShooterMenus
{
    /// <summary>
    /// Big message in the middle of the screen ("LEVEL 1 / OUTER RIM", "WAVE 2", "BOSS INCOMING"...).
    /// The LevelManager calls Show() for each level, wave and the boss.
    /// Without a LevelManager (autoWaves on) it shows "WAVE 1", "WAVE 2"... by itself each time new enemies arrive.
    /// Freezes while the game is paused.
    /// </summary>
    public class WaveBanner : MonoBehaviour
    {
        public CanvasGroup group;
        [Tooltip("Optional small line above the title, e.g. LEVEL 1.")]
        public TMP_Text kicker;
        public TMP_Text title;
        public TMP_Text subtitle;

        [Tooltip("Show WAVE n by itself when new enemies arrive. The LevelManager turns this off.")]
        public bool autoWaves = true;

        [Tooltip("Seconds the message stays fully visible.")]
        public float holdSeconds = 1.4f;
        [Tooltip("Seconds to fade in and to fade out.")]
        public float fadeSeconds = 0.3f;

        [Tooltip("Title glow colour for warnings (boss).")]
        public Color warningColor = new Color32(0xF0, 0x47, 0x9B, 0xFF);

        readonly HashSet<int> knownEnemies = new HashSet<int>();
        int wave;
        float shownAt = -100f;
        float nextCheck;
        Color normalTitleColor = Color.white;
        Color normalGlowColor;
        bool savedColors;

        void Start()
        {
            if (group != null) group.alpha = 0f;
            SaveColors();
            if (!autoWaves) return;

            foreach (EnemyController enemy in FindObjectsByType<EnemyController>(FindObjectsSortMode.None))
                knownEnemies.Add(enemy.GetInstanceID());

            wave = 1;
            Show("", "WAVE 1", "DESTROY EVERY ENEMY");
        }

        void Update()
        {
            if (GameFlow.Instance != null && GameFlow.Instance.HasEnded)
            {
                if (group != null) group.alpha = 0f;
                return;
            }

            if (autoWaves && Time.time >= nextCheck)
            {
                nextCheck = Time.time + 0.25f;
                CheckForNewEnemies();
            }

            if (group != null) group.alpha = AlphaAt(Time.time - shownAt);
        }

        void CheckForNewEnemies()
        {
            bool newArrived = false;
            foreach (EnemyController enemy in FindObjectsByType<EnemyController>(FindObjectsSortMode.None))
            {
                if (knownEnemies.Add(enemy.GetInstanceID())) newArrived = true;
            }
            if (!newArrived) return;

            wave++;
            if (GameFlow.SpawnersFinished()) Show("", "FINAL WAVE", "LAST ENEMIES INCOMING");
            else Show("", "WAVE " + wave, "ENEMIES INCOMING");
        }

        /// <summary>Shows a message. warning = pink title (boss).</summary>
        public void Show(string kickerText, string titleText, string subtitleText, bool warning = false)
        {
            SaveColors();
            if (kicker != null)
            {
                kicker.text = kickerText;
                kicker.gameObject.SetActive(!string.IsNullOrEmpty(kickerText));
            }
            if (title != null)
            {
                title.text = titleText;
                title.color = warning ? Color.Lerp(Color.white, warningColor, 0.25f) : normalTitleColor;
                if (title.fontSharedMaterial != null && title.fontSharedMaterial.HasProperty(ShaderUtilities.ID_GlowColor))
                {
                    Material m = title.fontMaterial;
                    m.SetColor(ShaderUtilities.ID_GlowColor, warning ? warningColor : normalGlowColor);
                }
            }
            if (subtitle != null) subtitle.text = subtitleText;
            shownAt = Time.time;
        }

        void SaveColors()
        {
            if (savedColors || title == null) return;
            savedColors = true;
            normalTitleColor = title.color;
            if (title.fontSharedMaterial != null && title.fontSharedMaterial.HasProperty(ShaderUtilities.ID_GlowColor))
                normalGlowColor = title.fontSharedMaterial.GetColor(ShaderUtilities.ID_GlowColor);
        }

        float AlphaAt(float t)
        {
            if (t < 0f) return 0f;
            float fade = Mathf.Max(0.01f, fadeSeconds);
            if (t < fade) return t / fade;
            if (t < fade + holdSeconds) return 1f;
            return Mathf.Clamp01(1f - (t - fade - holdSeconds) / fade);
        }
    }
}
