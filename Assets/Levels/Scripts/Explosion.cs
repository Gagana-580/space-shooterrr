using UnityEngine;

namespace SpaceShooterLevels
{
    /// <summary>Plays the explosion animation once and then removes the object.</summary>
    public class Explosion : MonoBehaviour
    {
        [Tooltip("Seconds before the explosion object is removed (length of the animation).")]
        public float lifetime = 1.2f;

        void Start()
        {
            Destroy(gameObject, lifetime);
        }
    }
}
