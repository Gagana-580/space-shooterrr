using System.Reflection;
using UnityEngine;

namespace SpaceShooterLevels
{
    /// <summary>
    /// Spawns the explosion when this ship is destroyed in the game (enemy health 0 or player out of hearts).
    /// Does nothing when the scene is simply closed or reloaded. Put this next to EnemyController or PlayerController.
    /// </summary>
    public class ExplodeOnDeath : MonoBehaviour
    {
        public GameObject explosionPrefab;
        [Tooltip("Size of the explosion for this ship.")]
        public float scale = 0.5f;

        static bool quitting;

        static readonly FieldInfo PlayerHealthField =
            typeof(PlayerController).GetField("currentHealth", BindingFlags.Instance | BindingFlags.NonPublic);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Init()
        {
            quitting = false;
            Application.quitting -= OnQuit;
            Application.quitting += OnQuit;
        }

        static void OnQuit() => quitting = true;

        void OnDestroy()
        {
            if (quitting || explosionPrefab == null || !gameObject.scene.isLoaded) return;
            if (!WasKilled()) return;

            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            explosion.transform.localScale = Vector3.one * scale;
        }

        bool WasKilled()
        {
            EnemyController enemy = GetComponent<EnemyController>();
            if (enemy != null) return enemy.health <= 0;

            PlayerController player = GetComponent<PlayerController>();
            if (player != null && PlayerHealthField != null) return (int)PlayerHealthField.GetValue(player) <= 0;

            return false;
        }
    }
}
