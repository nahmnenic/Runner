using System.Collections.Generic;
using UnityEngine;

namespace GameLevel
{
    public sealed class LevelsGenerator : MonoBehaviour
    {
        public Transform Player;
        [SerializeField] private DifficultyConfig difficulty;
        [SerializeField] private Player.CameraController followCamera;
        public Level FirstLevel;
        public float NextEntryX => last.End.position.x;

        // The scene owns FirstLevel. Only generated sections can be retired.
        private readonly Queue<Level> generated = new Queue<Level>();
        private Rigidbody2D playerBody;
        private Level last;
        private Level previousPrefab;
        private int sectionCount;
        private int hardStreak;

        private void Awake() => playerBody = Player.GetComponent<Rigidbody2D>();

        public void ResetRun()
        {
            while (generated.Count > 0) RetireOldest();
            FirstLevel.gameObject.SetActive(true);
            last = FirstLevel;
            previousPrefab = null;
            sectionCount = 1;
            hardStreak = 0;
        }

        public void Advance(int entryScore)
        {
            float ahead = followCamera ? Mathf.Max(15f, followCamera.VisibleAhead + 1f) : 15f;
            // After a restart the interpolated Transform can still show the previous run.
            float playerX = playerBody.position.x;
            if (playerX <= NextEntryX - ahead) return;
            var prefab = difficulty.Pick(entryScore, sectionCount, hardStreak, previousPrefab, out bool hard);
            if (!prefab)
            {
                Debug.LogError("Runner needs at least one valid level in its difficulty pools.", this);
                return;
            }
            var next = Instantiate(prefab);
            next.transform.position += last.End.position - next.Begin.position;
            next.gameObject.SetActive(true);
            previousPrefab = prefab;
            sectionCount++;
            hardStreak = hard ? hardStreak + 1 : 0;
            generated.Enqueue(next);
            last = next;
            if (generated.Count > 3 && generated.Peek().End.position.x < playerX)
                RetireOldest();
        }

        private void RetireOldest()
        {
            var level = generated.Dequeue();
            level.gameObject.SetActive(false);
            Destroy(level.gameObject);
        }
    }
}
