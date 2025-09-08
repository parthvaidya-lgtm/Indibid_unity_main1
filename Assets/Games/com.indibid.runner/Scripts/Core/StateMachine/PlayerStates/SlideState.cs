using System;
using System.Collections;
using com.indibid.runner.Events;
using UnityEngine;

namespace com.indibid.runner.Core
{
    // Need to encapsulated in a State Object !

    public class ColliderState
    {
        public Vector3 Center = new Vector3(0, 0.75f, 0);
        // public Vector3 Size = new Vector3(1.3f, 2.1f, 1);
        public float Size = 1.52f;

        public ColliderState()
        {
        }
        public ColliderState(Vector3 centre, float size)
        {
            Center = centre;
            Size = size;
        }
    }
    public class SlideState : PlayerState
    {
        private bool SlideStatus = false;
        private Progress StateProgress;
        private Vector3 m_CrouchCollideCentre = new Vector3(0, 0.2f, 0);
        private float m_CrouchCollideSize = 1f;
        private float SlideTime = 0.55f;
        private float timeSinceStart = 0;
        private bool m_IsSlidingEnd = false;

        private PlayerStateData m_PlayerData;
        public bool isSlideSkipped;

        protected override void InitializePlayerState(PlayerStateData playerData)
        {
            base.InitializePlayerState(playerData);
            m_PlayerData = playerData;

            InputSystem.GetInput += GetInput;
        }

        private void OnDestroy()
        {
            InputSystem.GetInput -= GetInput;  // Unsubscribe to avoid memory leaks
        }

        void GetInput(SwipeDirection direction)
        {
            // Cache and check the running state once
            if (!m_PlayerData.m_StateManager.IsStateActive<RunningState>()) return;

            if (direction == SwipeDirection.Down)
            {
                // if (m_PlayerData.m_StateManager.IsStateActive<RunningState>() && !m_PlayerData.m_StateManager.IsStateActive<JumpState>())
                SlideStatus = true;
            }

            if (direction == SwipeDirection.Up && m_PlayerData.m_StateManager.IsStateActive<SlideState>())
            {
                m_PlayerData.m_PlayerAnimator.SetTrigger("Jump");
            }
        }

        public override bool CanStart()
        {
            return StateProgress != Progress.Active && SlideStatus;
        }

        public override void Started()
        {
            Debug.Log("Slide state started");

            m_PlayerData.m_Collider.height = m_CrouchCollideSize;
            m_PlayerData.m_Collider.center = m_CrouchCollideCentre;

            StateProgress = Progress.Active;
            m_PlayerData.m_PlayerAnimator.SetBool("SlideState", true);
        }

        public override void UpdateState()
        {
            timeSinceStart += Time.deltaTime;
        }

        public override bool CanStop()
        {
            if (timeSinceStart > SlideTime)
            {
                timeSinceStart = 0f;
                m_IsSlidingEnd = true;
            }
            return m_IsSlidingEnd;
        }

        public override void Stopped()
        {
            Debug.Log("Slide state stopped");
            m_PlayerData.m_PlayerAnimator.SetBool("SlideState", false);
            ResetCollider();

            StateProgress = Progress.Completed;
            SlideStatus = false;
            m_IsSlidingEnd = false;
            isSlideSkipped = false;
        }

        public override void InActiveUpdate()
        {
            // Handle inactive state logic here
        }

        private void ResetCollider()
        {
            var collider = new ColliderState();
            m_PlayerData.m_Collider.height = collider.Size;
            m_PlayerData.m_Collider.center = collider.Center;
        }
    }


}

