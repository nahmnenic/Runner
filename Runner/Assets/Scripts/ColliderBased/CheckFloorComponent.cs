using System;
using System.Collections;
using UnityEngine;

namespace ColliderBased
{
    public class CheckFloorComponent : MonoBehaviour
    {
        [SerializeField] private string _tag;
        [SerializeField] private float _distance;
        public bool OnFloor;
        
        private void Update()
        {
            Debug.DrawRay(transform.position, -transform.up*_distance, Color.green, _distance);
            RaycastHit2D hit = Physics2D.Raycast(transform.position, -transform.up, _distance);
            if (hit.collider != null && hit.collider.gameObject.tag == _tag)
            {
                OnFloor = true;
            }
            else
            {
                OnFloor = false;
            }
        }
    }
}
