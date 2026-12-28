using UnityEngine;

namespace ColliderBased
{
    public sealed class DieComponent : MonoBehaviour
    {
        [SerializeField] private string _tag = "Enemy";
        public bool IsDead { get; private set; }
        public event System.Action Died;

        public void ResetDeath() => IsDead = false;

        public bool IsHazard(Collider2D other) => other.CompareTag(_tag);

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsHazard(other)) Die();
        }

        public void Die()
        {
            if (IsDead) return;
            IsDead = true;
            Died?.Invoke();
        }
    }
}
