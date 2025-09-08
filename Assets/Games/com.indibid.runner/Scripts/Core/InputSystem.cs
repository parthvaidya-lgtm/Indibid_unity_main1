using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace com.indibid.runner.Core
{
    /// <summary>
    /// Access this class to get Input Direction;
    /// </summary>
    public enum SwipeDirection
    {
        None,
        Up,
        Down,
        Left,
        Right,
        Tap
    }

    public enum Lane
    {
        Left,
        Middle,
        Right
    }

    public class InputSystem : MonoBehaviour
    {
        #region Public Static Actions

        public static Action<SwipeDirection> GetInput;

        #endregion

        #region Public Non Serialized

        [HideInInspector] public SwipeDirection swipeDirection = SwipeDirection.None;

        #endregion

        #region Private Fields

        private Vector2 firstTouchPos;
        private Vector2 lastTouchPos;
        private float MIN_SWIPE_DISTANCE = 0.01f;
        private bool swipeProcessed = false;

        #endregion

#if UNITY_EDITOR
        [SerializeField] private bool debugMode = true;
#endif

        #region Monobehaviour Methods

        private void Update()
        {
            if (Time.timeScale != 0)
            {
                HandlePlayerInput();
            }
            // Reset inputProcessed at the end of the frame, after handling input
        }

        #endregion

        private void HandlePlayerInput()
        {
            swipeDirection = GetSwipeDirection();

            if (swipeDirection != SwipeDirection.None)
            {
                GetInput?.Invoke(swipeDirection);
                swipeDirection = SwipeDirection.None;
            }
        }

#if UNITY_EDITOR
        private bool keyboardInputProcessed = false;
#endif
        public SwipeDirection GetSwipeDirection()
        {
            SwipeDirection toReturn = SwipeDirection.None;

#if UNITY_EDITOR
            if (debugMode)
            {
                if (!keyboardInputProcessed)
                {
                    if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
                    {
                        keyboardInputProcessed = true;
                        return SwipeDirection.Up;
                    }

                    if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
                    {
                        keyboardInputProcessed = true;
                        return SwipeDirection.Down;
                    }

                    if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
                    {
                        keyboardInputProcessed = true;
                        return SwipeDirection.Left;
                    }

                    if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
                    {
                        keyboardInputProcessed = true;
                        return SwipeDirection.Right;
                    }
                }

                // Reset the flag when any key is released
                if (Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.W) ||
                    Input.GetKeyUp(KeyCode.DownArrow) || Input.GetKeyUp(KeyCode.S) ||
                    Input.GetKeyUp(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.A) ||
                    Input.GetKeyUp(KeyCode.RightArrow) || Input.GetKeyUp(KeyCode.D))
                {
                    keyboardInputProcessed = false;
                }
            }
#endif

            // Check for Mobile Input
            toReturn = HandleMobileInput(toReturn);
            // toReturn = DragDirection(toReturn);

            return toReturn;
        }


        private bool isDragging = false; // Flag to track if a drag is in progress

        private SwipeDirection DragDirection(SwipeDirection toReturn)
        {
            const float ANGLE_THRESHOLD = 45f;
            Vector2 direction = PSControlSystemManager.GetInputVector("Drag"); // Get drag input
            const float DRAG_THRESHOLD = 0.1f; // Threshold to consider drag significant
            swipeProcessed = false; // Allow new swipe detection

            // Check if the drag direction is significant
            if (direction.magnitude > DRAG_THRESHOLD)
            {
                if (!isDragging) // This ensures the swipe is detected only once during the drag
                {
                    isDragging = true; // Mark as dragging in progress

                    float deltaX = direction.x;
                    float deltaY = direction.y;

                    // Ensure the swipe distance is significant
                    if (Mathf.Abs(deltaX) > MIN_SWIPE_DISTANCE * Screen.width ||
                        Mathf.Abs(deltaY) > MIN_SWIPE_DISTANCE * Screen.height)
                    {
                        float angle = Mathf.Atan2(deltaY, deltaX) * Mathf.Rad2Deg;
                        angle = (angle + 360) % 360; // Normalize angle between 0 and 360 degrees

                        // Horizontal swipe detection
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
                        // Vertical swipe detection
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
                        swipeProcessed = true; // Mark swipe as processed to avoid multiple detections
                    }
                }
            }
            else
            {
                // Reset the drag state when the drag magnitude falls below the threshold
                if (isDragging)
                {
                    isDragging = false; // Reset the drag flag, allowing new swipe detection
                }
            }

            return toReturn;
        }


        private SwipeDirection HandleMobileInput(SwipeDirection toReturn)
        {
            const float ANGLE_THRESHOLD = 45f;
            const float MIN_SWIPE_DISTANCE = 0.1f; // Minimum swipe distance as a fraction of the screen
            const float MIN_VERTICAL_SWIPE_SPEED = 600f; // Minimum vertical swipe speed for early detection

            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Began)
                {
                    firstTouchPos = touch.position;
                    swipeProcessed = false; // Allow a new swipe to be detected
                }
                else if (touch.phase == TouchPhase.Moved && !swipeProcessed)
                {
                    lastTouchPos = touch.position;
                    float deltaX = lastTouchPos.x - firstTouchPos.x;
                    float deltaY = lastTouchPos.y - firstTouchPos.y;

                    // Check for swipe distance or fast vertical swipe speed
                    if (Mathf.Abs(deltaX) > MIN_SWIPE_DISTANCE * Screen.width ||
                        Mathf.Abs(deltaY) > MIN_SWIPE_DISTANCE * Screen.height)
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
                        swipeProcessed = true; // Mark swipe as processed so it doesn't trigger again during this swipe
                        return toReturn;
                    }
                    // Early detection for fast vertical swipes
                    else if (!swipeProcessed && Mathf.Abs(deltaY) > Mathf.Abs(deltaX) &&
                             Mathf.Abs(touch.deltaPosition.y / touch.deltaTime) > MIN_VERTICAL_SWIPE_SPEED)
                    {
                        toReturn = deltaY > 0 ? SwipeDirection.Up : SwipeDirection.Down;
                        Debug.Log("Fast Vertical Swipe Detected: " + toReturn);
                        swipeProcessed = true;
                        return toReturn;
                    }
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    swipeProcessed = false; // Reset for the next swipe
                }
            }

            return toReturn;
        }
    }
}