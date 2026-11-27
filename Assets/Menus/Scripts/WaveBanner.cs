using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace SpaceShooterMenus
{
    /// <summary>
    /// Big "WAVE 1" message at the start of the game, then "WAVE 2", "WAVE 3"... each time new enemies
    /// arrive (for example from the EnemySpawner), and "FINAL WAVE" for the last one.
    /// Only watches the scene, so it works with any spawner. Freezes while the game is paused.
    /// </summary>
    public class WaveBanner : MonoBehaviour
    {
        public CanvasGroup group;
        public TMP_Text title;
        public TMP_Text subtitle;

        [Tooltip("Seconds the message stays fully visible.")]
        public float holdSeconds = 1.4f;
        [Tooltip("Seconds to fade in and to fade out.")]
        public float fadeSeconds = 0.3f;

        readonly HashSet<int> knownEnemies = new HashSet<int>();
        int wave;
        float shownAt = -100f;
        float nextCheck;

        void Start()
        {
            if (group != null) group.alpha = 0f;
            foreach (EnemyController enemy in FindObjectsByType<EnemyController>(FindObjectsSortMode.None))
                knownEnemies.Add(enemy.GetInstanceID());

            wave = 1;
            Show("WAVE 1", "DESTROY EVERY ENEMY");
        }

        void Update()
        {
            if (GameFlow.Instance != null && GameFlow.Instance.HasEnded)
            {
                if (group != null) group.alpha = 0f;
                return;
            }

            if (Time.time >= nextCheck)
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
            if (GameFlow.SpawnersFinished()) Show("FINAL WAVE", "LAST ENEMIES INCOMING");
            else Show("WAVE " + wave, "ENEMIES INCOMING");
        }

        void Show(string titleText, string subtitleText)
        {
            if (title != null) title.text = titleText;
            if (subtitle != null) subtitle.text = subtitleText;
            shownAt = Time.time;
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
