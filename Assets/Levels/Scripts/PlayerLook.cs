using UnityEngine;

namespace SpaceShooterLevels
{
    /// <summary>
    /// Switches the player's ship animation from the base ship to the upgraded ship
    /// after the first upgrade is picked. Put this on the player object.
    /// </summary>
    public class PlayerLook : MonoBehaviour
    {
        public Animator animator;
        public RuntimeAnimatorController baseShip;
        public RuntimeAnimatorController upgradedShip;

        public void SetUpgraded(bool upgraded)
        {
            if (animator == null) animator = GetComponent<Animator>();
            RuntimeAnimatorController look = upgraded ? upgradedShip : baseShip;
            if (animator != null && look != null) animator.runtimeAnimatorController = look;
        }
    }
}
