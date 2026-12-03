using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SpaceShooterMenus
{
    /// <summary>Selects a button when this panel opens, so arrow keys / Enter work straight away.</summary>
    public class SelectOnEnable : MonoBehaviour
    {
        public GameObject firstSelected;

        /// <summary>Until this time (unscaled) buttons stay quiet when selected, so opening a screen makes no hover sound.</summary>
        public static float QuietUntil;

        void OnEnable()
        {
            if (firstSelected != null && isActiveAndEnabled) StartCoroutine(SelectNextFrame());
        }

        IEnumerator SelectNextFrame()
        {
            yield return null; // works while Time.timeScale is 0
            if (EventSystem.current == null || firstSelected == null) yield break;
            QuietUntil = Time.unscaledTime + 0.1f;
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelected);
        }
    }
}
