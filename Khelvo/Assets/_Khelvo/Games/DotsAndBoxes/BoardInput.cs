using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>
    /// Follows one finger on the play area. Extra fingers are ignored. Buttons and messages lie above it,
    /// so touching them never reaches the board.
    /// </summary>
    public sealed class BoardInput : MonoBehaviour, IPointerDownHandler, IPointerUpHandler,
        IInitializePotentialDragHandler, IDragHandler
    {
        private int? finger;

        /// <summary>The finger touched or moved. Gives its place on the screen.</summary>
        public event Action<Vector2> Pointed;

        /// <summary>The finger was lifted at this place.</summary>
        public event Action<Vector2> Released;

        /// <summary>Forgets the current finger, so lifting it later does nothing.</summary>
        public void Cancel() => finger = null;

        public void OnPointerDown(PointerEventData data)
        {
            if (finger == null)
            {
                finger = data.pointerId;
                Pointed?.Invoke(data.position);
            }
        }

        // Without this, small slides would be ignored at first.
        public void OnInitializePotentialDrag(PointerEventData data) => data.useDragThreshold = false;

        public void OnDrag(PointerEventData data)
        {
            if (finger == data.pointerId)
            {
                Pointed?.Invoke(data.position);
            }
        }

        public void OnPointerUp(PointerEventData data)
        {
            if (finger == data.pointerId)
            {
                finger = null;
                Released?.Invoke(data.position);
            }
        }
    }
}
