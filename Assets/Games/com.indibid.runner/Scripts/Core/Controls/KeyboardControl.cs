using System;
using UnityEngine;
using UnityEngine.EventSystems;
namespace com.indibid.runner.Core
{
    public class KeyboardControl : PSControl
    {
        //     #region Public Static Actions

        //     public static Action<SwipeDirection> GetKeyboardInput;


        //     #endregion

        //     #region Private Fields

        //     [SerializeField] private bool debugMode = true;
        //     private bool keyboardInputProcessed = false;

        //     #endregion

        //     #region Monobehaviour Methods

        //     protected override void OnUpdate()
        //     {
        //         base.OnUpdate();
        //         HandleKeyboardInput();
        //     }

        //     protected override bool ValidTouch(Touch touch)
        //     {
        //         return true; ;
        //     }

        //     #endregion

        //     private void HandleKeyboardInput()
        //     {
        //         if (debugMode && !keyboardInputProcessed)
        //         {
        //             if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        //             {
        //                 keyboardInputProcessed = true;
        //                 GetKeyboardInput?.Invoke(SwipeDirection.Up);
        //             }
        //             else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        //             {
        //                 keyboardInputProcessed = true;
        //                 GetKeyboardInput?.Invoke(SwipeDirection.Down);
        //             }
        //             else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        //             {
        //                 keyboardInputProcessed = true;
        //                 GetKeyboardInput?.Invoke(SwipeDirection.Left);
        //             }
        //             else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        //             {
        //                 keyboardInputProcessed = true;
        //                 GetKeyboardInput?.Invoke(SwipeDirection.Right);
        //             }
        //         }

        //         // Reset the flag when any key is released
        //         if (Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.W) ||
        //             Input.GetKeyUp(KeyCode.DownArrow) || Input.GetKeyUp(KeyCode.S) ||
        //             Input.GetKeyUp(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.A) ||
        //             Input.GetKeyUp(KeyCode.RightArrow) || Input.GetKeyUp(KeyCode.D))
        //         {
        //             keyboardInputProcessed = false;
        //         }
        //     }

        [SerializeField]
        protected string m_HorizontalAxisName;
        [SerializeField]
        protected string m_VerticalAxisName;

        public string HorizontalAxisName => m_HorizontalAxisName;
        public string VerticalAxisName => m_VerticalAxisName;

        protected Vector2 m_InputVector = Vector2.zero;

        public enum Mode
        {
            Movement
        }

        [System.Serializable]
        public struct Scheme
        {
            public Mode mode;
        }

        protected RectTransform m_RectTransform;


        protected bool dragging;

        protected override bool ValidTouch(Touch touch)
        {
            return true;
        }

        protected override void OnStart()
        {
            base.OnStart();
            m_RectTransform = GetComponent<RectTransform>();
        }


        public override void OnPointerDown(PointerEventData eventData)
        {
            if (controlSystem != ControlSystem.Pointer)
                return;
            if (eventData == null)
                throw new System.ArgumentNullException(nameof(eventData));

            RectTransformUtility.ScreenPointToLocalPointInRectangle(transform.parent.GetComponentInParent<RectTransform>(), eventData.position, eventData.pressEventCamera, out m_PointerDownPos);
            PrepareJoystick(new Touch());
        }

        public override void OnDrag(PointerEventData eventData)
        {
            if (controlSystem != ControlSystem.Pointer)
                return;
            if (eventData == null)
                throw new System.ArgumentNullException(nameof(eventData));

            RectTransformUtility.ScreenPointToLocalPointInRectangle(transform.parent.GetComponentInParent<RectTransform>(), eventData.position, eventData.pressEventCamera, out var position);
            Touch touch = new Touch();
            touch.position = position;
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            if (controlSystem != ControlSystem.Pointer)
                return;
        }

        protected virtual void PrepareJoystick(Touch touch)
        {
            dragging = true;
            m_InputVector = Vector2.zero;
        }


        public float movementRange
        {
            get => m_MovementRange;
            set => m_MovementRange = value;
        }

        [SerializeField]
        protected float m_MovementRange = 50;

        protected Vector3 m_StartPos;
        protected Vector2 m_PointerDownPos;

        public override float GetAxis(string axisName)
        {
            if (!dragging && controlSystem == ControlSystem.Input)
                return 0;

            if (axisName == m_HorizontalAxisName)
                return m_InputVector.x;
            if (axisName == m_VerticalAxisName)
                return m_InputVector.y;

            return 0;
        }

        protected override void ResetKeyboardControls()
        {
            m_InputVector = Vector2.zero;
        }

        protected override void ProcessKeyboardInput()
        {
            m_InputVector = GetKeyInput();
        }
    }
}

