using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using SpaceShooterMenus;

namespace SpaceShooterLevels
{
    /// <summary>One group of the same enemy inside a wave, e.g. "4 x Herd Enemy".</summary>
    [System.Serializable]
    public class EnemyGroup
    {
        public GameObject prefab;
        [Min(1)] public int count = 1;
        [Tooltip("Seconds between two enemies of this group.")]
        public float spawnDelay = 1f;
        [Tooltip("Player shots needed to destroy one enemy. 0 = keep the prefab's value.")]
        public int hits = 10;
        [Tooltip("Seconds between this enemy's shots. 0 = keep the prefab's value.")]
        public float fireRate = 1.5f;
    }

    [System.Serializable]
    public class Wave
    {
        public List<EnemyGroup> groups = new List<EnemyGroup>();
    }

    [System.Serializable]
    public class LevelData
    {
        public string levelName = "OUTER RIM";
        public List<Wave> waves = new List<Wave>();
        [Tooltip("The final boss comes after the last wave.")]
        public bool bossAtEnd;
    }

    public enum UpgradeType { ExtraHeart, RapidFire, Thrusters }

    /// <summary>
    /// Runs the 3 levels: sends each wave through the EnemySpawner, starts the boss fight,
    /// counts the hearts lost for the stars, and shows the Level Complete and Upgrade screens
    /// between levels. Sits on the "Level Manager" object in the game scene.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [Header("Levels")]
        public List<LevelData> levels = new List<LevelData>();

        [Header("Scene")]
        public EnemySpawner spawner;
        public PlayerController player;
        public UIManager ui;
        public Vector2 spawnAreaMin = new Vector2(-7.5f, 1f);
        public Vector2 spawnAreaMax = new Vector2(7.5f, 3.8f);

        [Header("Boss")]
        public GameObject bossPrefab;
        public int bossHits = 120;
        public float bossFireRate = 1f;
        public Vector3 bossStartPosition = new Vector3(0f, 7f, 0f);

        [Header("Upgrades")]
        [Tooltip("Rapid Fire multiplies the time between shots by this (0.75 = 25% faster).")]
        public float rapidFireFactor = 0.75f;
        [Tooltip("Thrusters multiplies the move speed by this (1.25 = 25% faster).")]
        public float thrustersFactor = 1.25f;
        public PlayerLook playerLook;

        [Header("UI")]
        public WaveBanner banner;
        public TMP_Text levelLabel;
        public TMP_Text waveLabel;
        public LevelCompletePanel levelCompletePanel;
        public UpgradePanel upgradePanel;
        public BossHealthBar bossBar;

        public int CurrentLevel { get; private set; }
        public LevelData Current => levels[CurrentLevel];
        public bool IsLastLevel => CurrentLevel >= levels.Count - 1;

        /// <summary>Seconds played in the current level.</summary>
        public float LevelTime => Time.timeSinceLevelLoad - levelStartTime;

        static readonly FieldInfo PlayerHealthField =
            typeof(PlayerController).GetField("currentHealth", BindingFlags.Instance | BindingFlags.NonPublic);

        readonly HashSet<int> knownEnemies = new HashSet<int>();
        float levelStartTime;
        int heartsLost;
        int lastHealth;
        float baseFireRate;
        float baseMoveSpeed;
        int baseMaxHealth;

        void Awake()
        {
            Instance = this;
            CurrentLevel = Mathf.Clamp(RunProgress.Level, 0, Mathf.Max(0, levels.Count - 1));

            // This script starts the waves, not the spawner itself or the banner.
            if (spawner != null) spawner.spawnOnStart = false;
            if (banner != null) banner.autoWaves = false;

            // Upgrades picked earlier in this mission (before PlayerController.Start fills the hearts).
            if (player != null)
            {
                baseFireRate = player.fireRate;
                baseMoveSpeed = player.moveSpeed;
                baseMaxHealth = player.maxHealth;
                ApplyUpgradesToPlayer();
            }
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Start()
        {
            if (GameFlow.Instance != null) GameFlow.Instance.winWhenAllEnemiesDestroyed = false;

            // After a Retry the score goes back to what it was when this level started.
            if (ui != null && RunProgress.ScoreAtLevelStart > 0) ui.AddScore(RunProgress.ScoreAtLevelStart);

            if (player != null) EnsureHeartIcons(player.maxHealth);
            if (playerLook != null) playerLook.SetUpgraded(RunProgress.Upgrades > 0);
            if (bossBar != null) bossBar.Hide();

            if (levels.Count > 0) StartCoroutine(PlayLevel(CurrentLevel));
            else Debug.LogWarning("LevelManager: no levels set up.");
        }

        void Update()
        {
            if (player == null) return;
            int health = ReadPlayerHealth();
            if (health < lastHealth) heartsLost += lastHealth - health;
            lastHealth = health;
        }

        // ---------- Levels and waves ----------

        IEnumerator PlayLevel(int index)
        {
            CurrentLevel = index;
            RunProgress.Level = index;
            RunProgress.ScoreAtLevelStart = EndGamePanel.ReadScore(ui);
            LevelData level = levels[index];

            levelStartTime = Time.timeSinceLevelLoad;
            heartsLost = 0;
            lastHealth = ReadPlayerHealth();

            SetLabels("WAVE 1 / " + level.waves.Count);
            ShowBanner("LEVEL " + (index + 1), level.levelName, "WAVE 1 · DESTROY EVERY ENEMY", false);
            yield return new WaitForSeconds(1.5f);

            for (int w = 0; w < level.waves.Count; w++)
            {
                SetLabels("WAVE " + (w + 1) + " / " + level.waves.Count);
                if (w > 0)
                {
                    bool lastWave = w == level.waves.Count - 1 && !level.bossAtEnd;
                    ShowBanner("", "WAVE " + (w + 1), lastWave ? "LAST WAVE" : "ENEMIES INCOMING", false);
                    yield return new WaitForSeconds(1.2f);
                }

                foreach (EnemyGroup group in level.waves[w].groups)
                    yield return SpawnGroup(group);

                while (FindFirstObjectByType<EnemyController>() != null) yield return null;
                yield return new WaitForSeconds(0.6f);
            }

            if (level.bossAtEnd && bossPrefab != null) yield return BossFight();

            yield return new WaitForSeconds(1f);
            LevelFinished();
        }

        IEnumerator SpawnGroup(EnemyGroup group)
        {
            if (group == null || group.prefab == null || spawner == null) yield break;

            spawner.enemyPrefabs = new[] { group.prefab };
            spawner.enemiesToSpawn = group.count;
            spawner.initialSpawnDelay = 0.2f;
            spawner.spawnDelay = group.spawnDelay;
            spawner.enemyScale = 1f;
            spawner.minPosition = spawnAreaMin;
            spawner.maxPosition = spawnAreaMax;
            if (player != null) spawner.player = player.transform;

            spawner.BeginSpawning();
            while (!spawner.IsSpawningFinished)
            {
                ApplyStatsToNewEnemies(group);
                yield return null;
            }
            ApplyStatsToNewEnemies(group);
        }

        void ApplyStatsToNewEnemies(EnemyGroup group)
        {
            foreach (EnemyController enemy in FindObjectsByType<EnemyController>(FindObjectsSortMode.None))
            {
                if (!knownEnemies.Add(enemy.GetInstanceID())) continue;
                if (group.hits > 0) enemy.health = group.hits;
                if (group.fireRate > 0f) enemy.fireRate = group.fireRate;
            }
        }

        IEnumerator BossFight()
        {
            SetLabels("BOSS");
            ShowBanner("WARNING", "BOSS INCOMING", "DESTROY THE FINAL BOSS", true);
            SoundManager.Instance?.PlayBossWarning();
            yield return new WaitForSeconds(2.5f);

            GameObject boss = Instantiate(bossPrefab, bossStartPosition, Quaternion.identity);
            EnemyController enemy = boss.GetComponentInChildren<EnemyController>();
            BossController bossController = boss.GetComponentInChildren<BossController>();
            if (enemy != null)
            {
                knownEnemies.Add(enemy.GetInstanceID());
                enemy.isBoss = true;
                if (bossHits > 0) enemy.health = bossHits;
                if (bossFireRate > 0f) enemy.fireRate = bossFireRate;
            }
            if (bossBar != null) bossBar.Show(enemy, bossController, bossHits);

            bool angryShown = false;
            while (enemy != null)
            {
                if (!angryShown && bossController != null && bossController.IsAngry)
                {
                    angryShown = true;
                    ShowBanner("", "BOSS IS ANGRY!", "HALF HEALTH · 3 SHOTS AT ONCE", true);
                }
                yield return null;
            }
            if (bossBar != null) bossBar.Hide();
        }

        void LevelFinished()
        {
            if (player == null) return; // Game Over already showing

            float seconds = LevelTime;
            RunProgress.TimeOfFinishedLevels += seconds;
            int stars = heartsLost == 0 ? 3 : heartsLost <= 2 ? 2 : 1;
            if (CurrentLevel < RunProgress.Stars.Length) RunProgress.Stars[CurrentLevel] = stars;

            if (IsLastLevel)
            {
                if (GameFlow.Instance != null) GameFlow.Instance.EndGame(true); // Mission Complete
                return;
            }

            Freeze(true);
            ClearBullets();
            if (levelCompletePanel != null)
            {
                int left = ReadPlayerHealth();
                levelCompletePanel.Show(CurrentLevel + 1, Current.levelName, stars, heartsLost,
                    EndGamePanel.ReadScore(ui), seconds, left, player.maxHealth);
            }
            else ShowUpgrades();
        }

        // ---------- Between levels (called by the buttons) ----------

        public void ShowUpgrades()
        {
            if (levelCompletePanel != null) levelCompletePanel.Hide();
            int next = CurrentLevel + 1;
            if (upgradePanel != null && player != null)
                upgradePanel.Show(next + 1, levels[next].levelName, player.maxHealth);
            else StartNextLevel();
        }

        public void PickUpgrade(UpgradeType type)
        {
            bool first = RunProgress.Upgrades == 0;
            if (type == UpgradeType.ExtraHeart) RunProgress.ExtraHearts++;
            else if (type == UpgradeType.RapidFire) RunProgress.RapidFire++;
            else RunProgress.Thrusters++;

            ApplyUpgradesToPlayer();
            if (player != null) EnsureHeartIcons(player.maxHealth);
            if (first && playerLook != null) playerLook.SetUpgraded(true);
            SoundManager.Instance?.PlayPermanentUpgrade();

            if (upgradePanel != null) upgradePanel.Hide();
            StartNextLevel();
        }

        void StartNextLevel()
        {
            if (player != null)
            {
                player.Heal(player.maxHealth); // full hearts for the new level
                lastHealth = ReadPlayerHealth();
            }
            Freeze(false);
            StartCoroutine(PlayLevel(CurrentLevel + 1));
        }

        // ---------- Helpers ----------

        void ApplyUpgradesToPlayer()
        {
            if (player == null) return;
            player.fireRate = baseFireRate * Mathf.Pow(rapidFireFactor, RunProgress.RapidFire);
            player.moveSpeed = baseMoveSpeed * Mathf.Pow(thrustersFactor, RunProgress.Thrusters);
            player.maxHealth = baseMaxHealth + RunProgress.ExtraHearts;
        }

        /// <summary>Adds heart icons to the HUD when Extra Heart gives more than 4 hearts.</summary>
        void EnsureHeartIcons(int needed)
        {
            if (ui == null || ui.healthIcons == null || ui.healthIcons.Length < 2) return;
            var icons = new List<GameObject>(ui.healthIcons);
            while (icons.Count < needed)
            {
                GameObject last = icons[icons.Count - 1];
                GameObject before = icons[icons.Count - 2];
                GameObject copy = Instantiate(last, last.transform.parent);
                copy.name = "Heart " + (icons.Count + 1);
                if (last.transform is RectTransform a && before.transform is RectTransform b && copy.transform is RectTransform c)
                    c.anchoredPosition = a.anchoredPosition + (a.anchoredPosition - b.anchoredPosition);
                else
                    copy.transform.localPosition = last.transform.localPosition + (last.transform.localPosition - before.transform.localPosition);
                copy.SetActive(true);
                icons.Add(copy);
            }
            ui.healthIcons = icons.ToArray();
        }

        void Freeze(bool on)
        {
            Time.timeScale = on ? 0f : 1f;
            if (player != null) player.enabled = !on;
        }

        static void ClearBullets()
        {
            foreach (Projectile bullet in FindObjectsByType<Projectile>(FindObjectsSortMode.None))
                Destroy(bullet.gameObject);
        }

        int ReadPlayerHealth()
        {
            if (player == null || PlayerHealthField == null) return 0;
            return (int)PlayerHealthField.GetValue(player);
        }

        void SetLabels(string wave)
        {
            if (levelLabel != null) levelLabel.text = "LEVEL " + (CurrentLevel + 1) + " · " + Current.levelName;
            if (waveLabel != null) waveLabel.text = wave;
        }

        void ShowBanner(string kicker, string title, string subtitle, bool warning)
        {
            if (banner != null) banner.Show(kicker, title, subtitle, warning);
        }
    }
}
