using System;
using System.Collections.Generic;

namespace Khelvo.Games.NumberMerge
{
    /// <summary>
    /// Turns finger movement into swipes. Each touch gives at most one swipe, and every finger is
    /// followed separately, so quick swipes with two thumbs both count.
    /// </summary>
    public sealed class SwipeDetector
    {
        private readonly Dictionary<int, (float x, float y)> starts = new Dictionary<int, (float x, float y)>();

        public void Press(int finger, float x, float y) => starts[finger] = (x, y);

        public void Release(int finger) => starts.Remove(finger);

        public void Clear() => starts.Clear();

        /// <summary>Returns true once, when the finger has moved far enough. Y grows upwards.</summary>
        public bool TryMove(int finger, float x, float y, float minDistance, out MoveDirection direction)
        {
            direction = default;
            if (!starts.TryGetValue(finger, out (float x, float y) start))
            {
                return false;
            }

            float deltaX = x - start.x;
            float deltaY = y - start.y;
            bool sideways = Math.Abs(deltaX) > Math.Abs(deltaY);
            if (Math.Max(Math.Abs(deltaX), Math.Abs(deltaY)) < minDistance)
            {
                return false;
            }

            starts.Remove(finger);
            direction = sideways
                ? (deltaX > 0 ? MoveDirection.Right : MoveDirection.Left)
                : (deltaY > 0 ? MoveDirection.Up : MoveDirection.Down);
            return true;
        }
    }
}
