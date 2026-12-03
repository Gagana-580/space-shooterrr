using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShooterLevels
{
    /// <summary>
    /// The boss health bar at the top of the screen. The LevelManager shows it when the boss arrives.
    /// The fill shrinks from right to left (set the Fill's pivot X to 0) and turns pink at half health.
    /// Put this on an object that stays active; "bar" is the part that is shown and hidden.
    /// </summary>
    public class BossHealthBar : MonoBehaviour
    {
        public GameObject bar;
        public Image fill;
        public TMP_Text valueText;
        public Color normalColor = new Color32(0xFF, 0xD2, 0x4A, 0xFF);
        public Color angryColor = new Color32(0xF0, 0x47, 0x9B, 0xFF);

        EnemyController boss;
        BossController bossController;
        int maxHits = 1;
        bool showing;

        public void Show(EnemyController enemy, BossController controller, int hits)
        {
            boss = enemy;
            bossController = controller;
            maxHits = Mathf.Max(1, hits);
            showing = true;
            if (bar != null) bar.SetActive(true);
            Refresh();
        }

        public void Hide()
        {
            showing = false;
            boss = null;
            if (bar != null) bar.SetActive(false);
        }

        void Update()
        {
            if (!showing) return;
            if (boss == null) { Hide(); return; }
            Refresh();
        }

        void Refresh()
        {
            int health = boss != null ? Mathf.Max(0, boss.health) : 0;
            int max = bossController != null && bossController.MaxHealth > 0 ? bossController.MaxHealth : maxHits;
            float amount = Mathf.Clamp01((float)health / max);
            if (fill != null)
            {
                fill.rectTransform.localScale = new Vector3(amount, 1f, 1f);
                fill.color = amount <= 0.5f ? angryColor : normalColor;
            }
            if (valueText != null) valueText.text = health + " / " + max;
        }
    }
}
