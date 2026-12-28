using System.Collections.Generic;
using ColliderBased;
using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(DieComponent))]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class PlayerMove : MonoBehaviour
    {
        [Min(0)] public float Speed = 3.2f;
        [SerializeField, Min(0)] private float fallAcceleration = 32f;
        [SerializeField, Min(0)] private float maxFallSpeed = 12f;
        [SerializeField, Min(0)] private float coyoteTime = 0.1f;
        [SerializeField, Min(0)] private float inputBuffer = 0.1f;
        [SerializeField, Min(0)] private float groundTolerance = 0.025f;
        [SerializeField, Min(0)] private float verticalLimit = 5f;

        private readonly List<RaycastHit2D> hits = new List<RaycastHit2D>(8);
        private Vector2 spawnPosition;
        private Vector2 spawnOffset;
        private Rigidbody2D body;
        private BoxCollider2D box;
        private SpriteRenderer sprite;
        private DieComponent death;
        private Vector2 gravity = Vector2.down;
        private float lastSupported = float.NegativeInfinity;
        private float queuedAt = float.NegativeInfinity;
        private float fallSpeed;
        private bool running;

        public float StartX => spawnPosition.x;
        public float ForwardDistance => Mathf.Max(0f, body.position.x - StartX);

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            box = GetComponent<BoxCollider2D>();
            sprite = GetComponent<SpriteRenderer>();
            death = GetComponent<DieComponent>();
            spawnPosition = body.position;
            spawnOffset = box.offset;
            body.gravityScale = 0;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        public void QueueTeleport()
        {
            if (running) queuedAt = Time.time;
        }

        private void FixedUpdate()
        {
            if (!running || death.IsDead) return;

            var bounds = box.bounds;
            if (Mathf.Abs(bounds.center.y) - bounds.extents.y > verticalLimit)
            {
                death.Die();
                return;
            }

            float now = Time.fixedTime;
            bool grounded = FollowSurface();
            if (grounded) lastSupported = now;
            if (now - lastSupported <= coyoteTime && now - queuedAt <= Mathf.Max(inputBuffer, Time.fixedDeltaTime))
            {
                queuedAt = float.NegativeInfinity;
                if (!Teleport(bounds))
                {
                    death.Die();
                    return;
                }
                // A short ledge can end before the next physics step.
                lastSupported = now;
                grounded = true;
            }

            fallSpeed = grounded ? 0f : Mathf.Min(maxFallSpeed, fallSpeed + fallAcceleration * Time.fixedDeltaTime);
            body.linearVelocity = Vector2.right * Speed + gravity * fallSpeed;
        }

        // Stay just outside the combined contact margins of two adjacent boxes.
        // Otherwise the leading corner can catch the next tile's vertical edge.
        private static float SurfaceGap => 2f * Physics2D.defaultContactOffset + 0.002f;

        private bool FollowSurface()
        {
            float gap = SurfaceGap;
            box.Cast(gravity, new ContactFilter2D { useTriggers = false }, hits, Mathf.Max(groundTolerance, gap + 0.003f));
            foreach (var hit in hits)
            {
                if (!hit.collider.CompareTag("Floor") || Vector2.Dot(hit.normal, gravity) >= -0.5f)
                    continue;
                if (hit.distance < gap - 0.0005f)
                    body.position -= gravity * (gap - hit.distance);
                return true;
            }
            return false;
        }

        private bool Teleport(Bounds bounds)
        {
            Vector2 direction = -gravity;
            float distance = verticalLimit - direction.y * bounds.center.y - bounds.extents.y;
            if (distance <= 0) return false;

            box.Cast(direction, new ContactFilter2D { useTriggers = true }, hits, distance);
            float surface = float.PositiveInfinity;
            float hazard = float.PositiveInfinity;
            foreach (var hit in hits)
            {
                if (death.IsHazard(hit.collider))
                    hazard = Mathf.Min(hazard, hit.distance);
                else if (hit.collider.CompareTag("Floor") && !hit.collider.isTrigger &&
                         direction.y * (hit.collider.bounds.center.y - bounds.center.y) > 0)
                    surface = Mathf.Min(surface, hit.distance);
            }
            if (float.IsPositiveInfinity(surface) || hazard <= surface) return false;

            // Both the sprite and collider pivot at the feet. Mirror the offset about the pivot.
            float offset = box.bounds.center.y - body.position.y;
            box.offset = new Vector2(box.offset.x, -box.offset.y);
            sprite.flipY = !sprite.flipY;
            body.position += direction * (surface - SurfaceGap) + Vector2.up * (2f * offset);
            gravity = direction;
            return true;
        }

        public void Freeze()
        {
            running = false;
            queuedAt = lastSupported = float.NegativeInfinity;
            body.linearVelocity = Vector2.zero;
        }

        public void StartRun()
        {
            Freeze();
            death.ResetDeath();
            gravity = Vector2.down;
            fallSpeed = 0;
            box.offset = spawnOffset;
            sprite.flipY = false;
            body.position = spawnPosition;
            running = true;
        }
    }
}
