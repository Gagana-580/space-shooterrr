using UnityEngine;

namespace SpaceShooterMenus
{
    /// <summary>
    /// Player settings saved with PlayerPrefs. The sound volume is applied as soon as the game starts,
    /// in every scene, through AudioListener.volume (so every sound in the game follows it).
    /// </summary>
    public static class GameSettings
    {
        const string VolumeKey = "SpaceShooter.Volume";

        /// <summary>Sound volume from 0 (mute) to 1 (full).</summary>
        public static float Volume
        {
            get => Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 1f));
            set
            {
                float v = Mathf.Clamp01(value);
                PlayerPrefs.SetFloat(VolumeKey, v);
                PlayerPrefs.Save();
                AudioListener.volume = v;
            }
        }

        public static bool Fullscreen
        {
            get => Screen.fullScreen;
            set => Screen.fullScreen = value;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void ApplySavedSettings()
        {
            AudioListener.volume = Volume;
        }
    }
}
