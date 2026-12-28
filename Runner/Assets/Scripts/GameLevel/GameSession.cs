using ColliderBased;
using Player;
using UnityEngine;

namespace GameLevel
{
    [RequireComponent(typeof(LevelsGenerator))]
    public sealed class GameSession : MonoBehaviour
    {
        public enum Phase { Waiting, Running, Paused, Dead }
        public Phase State { get; private set; }
        [SerializeField, Min(0.01f)] private float distancePerPoint = 2.5f;
        public int Score { get; private set; }
        public int BestScore { get; private set; }

        private const string BestScoreKey = "Runner.BestDistanceScore.v1";
        private bool bestChanged;

        private readonly RunnerInput input = new RunnerInput();
        private LevelsGenerator levels;
        private PlayerMove player;
        private DieComponent death;
        private int deathFrame;
        private float previousScale;

        private void Start()
        {
            BestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
            levels = GetComponent<LevelsGenerator>();
            player = levels.Player.GetComponent<PlayerMove>();
            death = player.GetComponent<DieComponent>();
            death.Died += EndRun;
            player.Freeze();
            levels.ResetRun();
            ExtendTrack();
        }

        private void Update()
        {
            if (State == Phase.Paused) return;
            if (input.Pressed()) HandlePress();
            if (State != Phase.Running) return;
            UpdateScore();
            ExtendTrack();
        }

        private int PointsFor(float distance) => Mathf.FloorToInt(distance / distancePerPoint);

        private void ExtendTrack()
        {
            // Choose by the score at the seam, independently of how far ahead we spawn.
            levels.Advance(PointsFor(levels.NextEntryX - player.StartX));
        }

        private void UpdateScore()
        {
            int points = PointsFor(player.ForwardDistance);
            Score = Mathf.Max(Score, points);
            if (Score <= BestScore) return;
            BestScore = Score;
            bestChanged = true;
        }

        private void SaveBest()
        {
            if (!bestChanged) return;
            PlayerPrefs.SetInt(BestScoreKey, BestScore);
            PlayerPrefs.Save();
            bestChanged = false;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) SaveBest();
        }

        private void OnApplicationQuit() => SaveBest();

        private void HandlePress()
        {
            if (State == Phase.Running)
            {
                player.QueueTeleport();
                return;
            }

            // Physics may report death before Update sees this frame's input.
            if (State == Phase.Dead && Time.frameCount == deathFrame) return;
            if (State == Phase.Dead || !levels.FirstLevel.gameObject.activeInHierarchy)
                levels.ResetRun();
            player.StartRun();
            Score = 0;
            State = Phase.Running;
        }

        private void EndRun()
        {
            // A collision can happen before Update processes the final physics step.
            UpdateScore();
            SaveBest();
            deathFrame = Time.frameCount;
            State = Phase.Dead;
            player.Freeze();
        }

        public void Pause()
        {
            if (State != Phase.Running) return;
            UpdateScore();
            SaveBest();
            State = Phase.Paused;
            previousScale = Time.timeScale;
            Time.timeScale = 0;
        }

        public void Resume()
        {
            if (State != Phase.Paused) return;
            Time.timeScale = previousScale;
            State = Phase.Running;
        }

        private void OnDestroy()
        {
            SaveBest();
            if (death) death.Died -= EndRun;
            Resume();
        }
    }
}
