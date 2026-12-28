using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(Camera))]
    public sealed class CameraController : MonoBehaviour
    {
        [SerializeField, Range(0.1f, 0.5f)] private float playerViewportX = 0.27f;
        private Camera view;
        private PlayerMove _player;

        private void Awake() => view = GetComponent<Camera>();

        private float ViewWidth => 2f * view.orthographicSize * view.aspect;
        public float VisibleAhead => (1f - playerViewportX) * ViewWidth;

        private void Start()
        {
            _player = FindAnyObjectByType<PlayerMove>();
        }

        private void LateUpdate()
        {
            if (!_player) return;
            var position = transform.position;
            position.x = _player.transform.position.x + (0.5f - playerViewportX) * ViewWidth;
            transform.position = position;
        }
    }
}
