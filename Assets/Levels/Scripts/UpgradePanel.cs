using TMPro;
using UnityEngine;

namespace SpaceShooterLevels
{
    /// <summary>
    /// "CHOOSE AN UPGRADE" screen after Level 1 and Level 2. Each card is a button that calls one
    /// of the Pick methods. Put this on the panel object (it starts hidden).
    /// </summary>
    public class UpgradePanel : MonoBehaviour
    {
        public TMP_Text kickerText;
        [Tooltip("Text on the Extra Heart card, e.g. '+1 MAX HEART (4 TO 5)'.")]
        public TMP_Text extraHeartInfo;

        public void Show(int nextLevelNumber, string nextLevelName, int currentMaxHearts)
        {
            if (kickerText != null) kickerText.text = "NEXT: LEVEL " + nextLevelNumber + " · " + nextLevelName;
            if (extraHeartInfo != null)
                extraHeartInfo.text = "+1 MAX HEART\n(" + currentMaxHearts + " TO " + (currentMaxHearts + 1) + " HEARTS)";
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        // Card buttons
        public void PickExtraHeart() => Pick(UpgradeType.ExtraHeart);
        public void PickRapidFire() => Pick(UpgradeType.RapidFire);
        public void PickThrusters() => Pick(UpgradeType.Thrusters);

        static void Pick(UpgradeType type)
        {
            if (LevelManager.Instance != null) LevelManager.Instance.PickUpgrade(type);
        }
    }
}
