using UnityEngine;

namespace SpaceShooterLevels
{
    /// <summary>
    /// Final boss movement and extra attack. Flies in from the top, then slides from side to side.
    /// Below half health it also fires 3 bullets at once (a spread aimed at the player).
    /// Health, the normal aimed shot and the explosion sounds come from the EnemyController on the same object.
    /// </summary>
    [RequireComponent(typeof(EnemyController))]
    public class BossController : MonoBehaviour
    {
        [Header("Movement")]
        [Tooltip("Height where the boss stops after flying in.")]
        public float stopY = 2.6f;
        public float entrySpeed = 2f;
        [Tooltip("How far left and right the boss slides from the middle.")]
        public float sideRange = 5.5f;
        [Tooltip("Seconds for one full slide left and right.")]
        public float sideCycleSeconds = 8f;

        [Header("Spread attack (below half health)")]
        public float spreadInterval = 1.4f;
        [Tooltip("Angle between the 3 bullets.")]
        public float spreadAngle = 25f;

        EnemyController enemy;
        int maxHealth;
        bool entered;
        float swayTime;
        float nextSpread;

        public int MaxHealth => maxHealth;
        public bool IsAngry => enemy != null && maxHealth > 0 && enemy.health <= maxHealth / 2;

        void Awake()
        {
            enemy = GetComponent<EnemyController>();
        }

        void Start()
        {
            // Read after the LevelManager has set the boss health.
            maxHealth = Mathf.Max(1, enemy.health);
        }

        void Update()
        {
            Vector3 position = transform.position;
            if (!entered)
            {
                position.y = Mathf.MoveTowards(position.y, stopY, entrySpeed * Time.deltaTime);
                entered = Mathf.Approximately(position.y, stopY);
            }
            else
            {
                swayTime += Time.deltaTime;
                float cycle = Mathf.Max(0.5f, sideCycleSeconds);
                position.x = Mathf.Sin(swayTime / cycle * Mathf.PI * 2f) * sideRange;
            }
            transform.position = position;

            if (entered && IsAngry && Time.time >= nextSpread)
            {
                nextSpread = Time.time + spreadInterval;
                FireSpread();
            }
        }

        void FireSpread()
        {
            if (enemy.enemyFireballPrefab == null || enemy.firePoint == null) return;

            Vector3 origin = enemy.firePoint.position;
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            Vector3 aim = player != null ? (player.transform.position - origin).normalized : Vector3.down;

            for (int i = -1; i <= 1; i++)
            {
                Vector3 direction = Quaternion.Euler(0f, 0f, i * spreadAngle) * aim;
                GameObject bullet = Instantiate(enemy.enemyFireballPrefab, origin, Quaternion.identity);
                Projectile projectile = bullet.GetComponent<Projectile>();
                if (projectile != null) projectile.direction = direction;
            }
            SoundManager.Instance?.PlayEnemyShoot();
        }
    }
}
