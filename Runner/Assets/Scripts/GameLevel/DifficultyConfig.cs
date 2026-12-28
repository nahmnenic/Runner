using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace GameLevel
{
    [CreateAssetMenu(menuName = "Runner/Difficulty Config")]
    public sealed class DifficultyConfig : ScriptableObject
    {
        [Serializable]
        private struct Band
        {
            [Min(0)] public int FromScore;
            [Min(0)] public int Easy, Medium, Hard;

            public Band(int score, int easy, int medium, int hard)
            {
                FromScore = score;
                Easy = easy;
                Medium = medium;
                Hard = hard;
            }
        }

        [SerializeField] private Level[] easy, medium, hard;
        [SerializeField, Min(1)] private int openingEasySections = 3;
        [SerializeField, Min(1)] private int maxConsecutiveHard = 3;
        [SerializeField] private Band[] weights =
        {
            new Band(0, 100, 0, 0),
            new Band(10, 80, 20, 0),
            new Band(20, 60, 40, 0),
            new Band(30, 30, 60, 10),
            new Band(40, 10, 60, 30),
            new Band(50, 5, 45, 50),
            new Band(75, 0, 30, 70),
            new Band(100, 0, 15, 85)
        };

        // Keep the run history on the generator, never on this shared asset.
        public Level Pick(int score, int sectionsPlayed, int hardStreak, Level previous, out bool isHard)
        {
            var band = new Band(0, 100, 0, 0);
            foreach (var row in weights)
                if (row.FromScore <= score && row.FromScore >= band.FromScore) band = row;

            var e = Sample(easy, previous);
            var m = Sample(medium, previous);
            var h = Sample(hard, previous);
            isHard = false;
            if (sectionsPlayed < openingEasySections && e) return e;
            int a = e ? band.Easy : 0;
            int b = m ? band.Medium : 0;
            int c = h && hardStreak < maxConsecutiveHard ? band.Hard : 0;
            if (a + b + c == 0)
            {
                if (m && hardStreak >= maxConsecutiveHard) return m;
                if (e) return e;
                if (m) return m;
                isHard = h != null;
                return h ? h : previous;
            }
            int roll = Random.Range(0, a + b + c);
            if (roll < a) return e;
            if (roll < a + b) return m;
            isHard = true;
            return h;
        }

        private static Level Sample(Level[] pool, Level previous)
        {
            Level choice = null;
            int count = 0;
            foreach (var item in pool)
            {
                if (!item || item == previous || !item.Begin || !item.End) continue;
                if (Random.Range(0, ++count) == 0) choice = item;
            }
            return choice;
        }
    }
}
