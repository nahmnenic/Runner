using GameLevel;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public sealed class InLevelUI : MonoBehaviour
    {
        [SerializeField] private Text _points;
        [SerializeField] private GameSession session;
        [SerializeField] private GameObject pauseButton;
        private int displayed = -1;
        private GameSession.Phase displayedPhase;

        private void LateUpdate()
        {
            bool running = session.State == GameSession.Phase.Running;
            if (pauseButton.activeSelf != running) pauseButton.SetActive(running);

            if (displayed == session.Score && displayedPhase == session.State) return;
            displayed = session.Score;
            displayedPhase = session.State;
            _points.text = displayedPhase switch
            {
                GameSession.Phase.Waiting => $"Рекорд {session.BestScore}",
                GameSession.Phase.Dead => $"{displayed}\nРекорд {session.BestScore}",
                _ => displayed.ToString()
            };
        }

        public void StopLevel() => session.Pause();
        public void ContinueLevel() => session.Resume();
    }
}
