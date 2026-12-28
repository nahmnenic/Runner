using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Player
{
    internal sealed class RunnerInput
    {
        private readonly List<RaycastResult> results = new List<RaycastResult>();

        public bool Pressed()
        {
            if (Input.GetKeyDown(KeyCode.Space)) return true;
            if (Input.touchCount > 0)
            {
                var touch = Input.GetTouch(0);
                return touch.phase == TouchPhase.Began && !OverControl(touch.position);
            }
            return Input.GetMouseButtonDown(0) && !OverControl(Input.mousePosition);
        }

        private bool OverControl(Vector2 position)
        {
            var events = EventSystem.current;
            if (!events) return false;
            events.RaycastAll(new PointerEventData(events) { position = position }, results);
            foreach (var hit in results)
                if (hit.gameObject.GetComponentInParent<Selectable>()) return true;
            return false;
        }
    }
}
