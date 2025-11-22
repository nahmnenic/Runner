using System;
using Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ColliderBased
{
    public class DieComponent : MonoBehaviour
    {
        [SerializeField] private string _tag;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.tag == _tag)
            {
                Die();
            }
        }
        
        private void Die()
        {
            SceneManager.LoadScene("Game");
        }
    }
}
