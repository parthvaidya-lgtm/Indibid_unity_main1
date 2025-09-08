using System;
using UnityEngine;

namespace com.indibid.runner.Core
{
    public class SwipeControl : PSControl
    {
        #region Public Static Actions

        public static Action<SwipeDirection> GetInput;

        #endregion

        #region Private Fields

        private Vector2 firstTouchPos;
        private Vector2 lastTouchPos;
        private const float MIN_SWIPE_DISTANCE = 0.05f; // Minimum swipe distance as a percentage of screen width/height
        private bool swipeProcessed = false;

        #endregion

        protected override bool ValidTouch(Touch touch)
        {
            // Validate the touch if needed. By default, assume all touches are valid.
            return true;
        }

        protected override void TouchesBegan(params Touch[] touches)
        {
            // When a touch begins, record the starting position
            if (touches.Length > 0)
            {
                firstTouchPos = touches[0].position;
                swipeProcessed = false; // Allow a new swipe to be detected
            }
        }

        protected override void TouchesMoved(params Touch[] touches)
        {
            // When the touch moves, detect the swipe direction if it hasn't been processed yet
            if (touches.Length > 0 && !swipeProcessed)
            {
                lastTouchPos = touches[0].position;
                var swipeDirection = DetectSwipeDirection();
                if (swipeDirection != SwipeDirection.None)
                {
                    GetInput?.Invoke(swipeDirection);
                    swipeProcessed = true;
                }
            }
        }

        protected override void TouchesEnded(params Touch[] touches)
        {
            // Reset the swipe processing after the touch ends
            swipeProcessed = false;
        }

        private SwipeDirection DetectSwipeDirection()
        {
            const float ANGLE_THRESHOLD = 45f;
            SwipeDirection toReturn = SwipeDirection.None;

            float deltaX = lastTouchPos.x - firstTouchPos.x;
            float deltaY = lastTouchPos.y - firstTouchPos.y;

            if (Mathf.Abs(deltaX) > MIN_SWIPE_DISTANCE * Screen.width || Mathf.Abs(deltaY) > MIN_SWIPE_DISTANCE * Screen.height)
            {
                float angle = Mathf.Atan2(deltaY, deltaX) * Mathf.Rad2Deg;
                angle = (angle + 360) % 360;

                if (Mathf.Abs(deltaX) > Mathf.Abs(deltaY))
                {
                    if (angle < ANGLE_THRESHOLD || angle > 360 - ANGLE_THRESHOLD)
                    {
                        toReturn = SwipeDirection.Right;
                    }
                    else if (angle > 180 - ANGLE_THRESHOLD && angle < 180 + ANGLE_THRESHOLD)
                    {
                        toReturn = SwipeDirection.Left;
                    }
                }
                else
                {
                    if (angle > 90 - ANGLE_THRESHOLD && angle < 90 + ANGLE_THRESHOLD)
                    {
                        toReturn = SwipeDirection.Up;
                    }
                    else if (angle > 270 - ANGLE_THRESHOLD && angle < 270 + ANGLE_THRESHOLD)
                    {
                        toReturn = SwipeDirection.Down;
                    }
                }

                Debug.Log("Swipe Detected: " + toReturn);
            }

            return toReturn;
        }
    }
}
