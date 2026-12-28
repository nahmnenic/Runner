using ColliderBased;
using UnityEngine;

namespace Player
{
    public class PlayerMove : MonoBehaviour
    {
        public Transform RayPos;
        public float Speed;
        public float FallPower;
        private Rigidbody2D _rb;
        private CheckFloorComponent _checkFloor;
        private Vector2 movementDirection;
        private bool _isPlay = true;

        private void Start()
        {
            _rb = GetComponent<Rigidbody2D>();
            _checkFloor = GetComponentInChildren<CheckFloorComponent>();
            movementDirection = movementDirection.normalized;
        }

        private void FixedUpdate()
        {
            if (!_isPlay) return;

            if (_checkFloor.OnFloor)
                _rb.linearVelocity = new Vector2(Speed, 0);
            else
                _rb.linearVelocity = new Vector2(Speed, FallPower*_rb.gravityScale);
        }

        private void Update()
        {
            if (!_isPlay) return;
            RaycastHit2D hit = Physics2D.Raycast(RayPos.position, RayPos.up);
            if (Input.GetKeyDown(KeyCode.E) && _checkFloor.OnFloor)
            {
                transform.Rotate(180,0,0);
                var objTransform = hit.transform;
                transform.position = new Vector3(transform.position.x, objTransform.position.y, transform.position.y);
                _rb.gravityScale *= -1;
            }
        }

        public void StopGame()
        {
            _isPlay = false;
            movementDirection = Vector2.zero;
            
        }
        
        public void ContinueGame()
        {
            _isPlay = true;
            //movementDirection = Vector2.right;
        }
    }
}
