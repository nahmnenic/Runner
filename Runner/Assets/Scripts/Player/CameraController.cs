using System;
using UnityEngine;

namespace Player
{
    public class CameraController : MonoBehaviour
    {
        private PlayerMove _player;
        private void Start()
        {
            _player = FindAnyObjectByType<PlayerMove>();
        }

        private void FixedUpdate()
        {
            var posx = _player.transform.position.x;
            transform.position = new Vector3(posx, 0, -10);
        }
    }
}
