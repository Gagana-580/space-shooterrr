using UnityEngine;

namespace SpaceShooterLevels
{
    /// <summary>
    /// Remembers the mission between scene reloads (Retry level / Restart): the level you are on,
    /// your score when that level started, the upgrades you picked and the stars you earned.
    /// A new mission starts when PLAY is pressed on the main menu.
    /// </summary>
    public static class RunProgress
    {
        public const int MaxLevels = 3;

        /// <summary>Current level, 0 = Level 1.</summary>
        public static int Level;
        public static int ScoreAtLevelStart;
        /// <summary>Seconds played in the levels already finished.</summary>
        public static float TimeOfFinishedLevels;

        public static int ExtraHearts;
        public static int RapidFire;
        public static int Thrusters;

        public static readonly int[] Stars = new int[MaxLevels];

        public static int Upgrades => ExtraHearts + RapidFire + Thrusters;

        public static int TotalStars
        {
            get
            {
                int total = 0;
                foreach (int s in Stars) total += s;
                return total;
            }
        }

        public static void NewRun()
        {
            Level = 0;
            ScoreAtLevelStart = 0;
            TimeOfFinishedLevels = 0f;
            ExtraHearts = 0;
            RapidFire = 0;
            Thrusters = 0;
            for (int i = 0; i < Stars.Length; i++) Stars[i] = 0;
        }

        // Start clean every time Play mode starts in the editor.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetWhenGameStarts() => NewRun();
    }
}
