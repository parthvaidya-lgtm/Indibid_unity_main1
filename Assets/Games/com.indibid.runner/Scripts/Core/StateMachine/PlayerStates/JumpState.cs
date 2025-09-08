using System.Collections;
using com.indibid.runner.Events;
using UnityEngine;

namespace com.indibid.runner.Core
{
    public class JumpState : PlayerState
    {
        [SerializeField] private float AscendSpeed = 1f;
        [SerializeField] private float DescendSpeed = 1.2f;
        [SerializeField] private float gravityMultiplier = 2f;
        [SerializeField] private AnimationCurve JumpCurve = AnimationCurve.Linear(0, 0, 1, 1);
        [SerializeField] private CameraController cameraController;

        private bool JumpStatus = false;
        private Progress StateProgress = Progress.Inactive;
        private bool quickFalling = false;
        private float jumpTime;
        public bool forceStop = false;
        private float initialYOffset;
        private float jumpHeight = 2.3f;
        private float jumpDuration = 0.55f;
        private bool isJumping = false;

        private float time;
        private PlayerStateData m_PlayerData;
        private float curveValue;

        private bool isJumpSkipped;
        protected override void InitializePlayerState(PlayerStateData playerData)
        {
            base.InitializePlayerState(playerData);
            m_PlayerData = playerData;

            InputSystem.GetInput += GetInput;

            if (m_PlayerData.m_LaneRunner != null)
            {
                m_PlayerData.m_DefaultYOffset = m_PlayerData.m_LaneRunner.motion.offset.y;
                initialYOffset = m_PlayerData.m_DefaultYOffset;
            }
        }

        private void OnDestroy()
        {
            InputSystem.GetInput -= GetInput;  // Unsubscribe to avoid memory leaks
        }

        private void GetInput(SwipeDirection direction)
        {
            if (!m_PlayerData.m_LaneRunner.gameObject.activeInHierarchy) return;
            if (!m_PlayerData.m_StateManager.IsStateActive<RunningState>()) return;

            switch (direction)
            {
                case SwipeDirection.Up:
                    if (IsGrounded() && !isJumping)
                    {
                        JumpStatus = true;
                        m_PlayerData.m_PlayerAnimator.SetBool("JumpState", true);
                        Jump();
                    }
                    break;

                case SwipeDirection.Down:
                    if (isJumping && !quickFalling)
                    {
                        QuickFall();
                        m_PlayerData.m_PlayerAnimator.SetTrigger("Slide");
                    }
                    break;
            }
        }

        private void Jump()
        {
            forceStop = false;
            isJumping = true;
            quickFalling = false;
            jumpTime = 0f;
            time = 0f;
        }

        private void QuickFall()
        {
            quickFalling = true;
            jumpTime = Mathf.Max(jumpTime, 90f);
        }

        public override bool CanStart()
        {
            return StateProgress != Progress.Active && JumpStatus;
        }

        public override bool CanStop()
        {
            if (forceStop)
            {
                isJumping = false;
                quickFalling = false;
                return true;
            }
            if (jumpTime >= 180f)
            {
                m_PlayerData.m_LaneRunner.motion.offset.y = m_PlayerData.m_DefaultYOffset;
                isJumping = false;
                quickFalling = false;
                return true;
            }
            return false;
        }

        public override void Started()
        {
            StateProgress = Progress.Active;
        }

        public override void Stopped()
        {
            m_PlayerData.m_PlayerAnimator.SetBool("JumpState", false);
            isJumpSkipped = false;
            StateProgress = Progress.Completed;
            JumpStatus = false;
        }

        private bool IsGrounded()
        {
            float tolerance = 0.001f;
            return Mathf.Abs(m_PlayerData.m_LaneRunner.motion.offset.y - m_PlayerData.m_DefaultYOffset) <= tolerance;
        }

        public override void FixedUpdateState()
        {
            if (!isJumping) return;
            if (forceStop) return;

            time += Time.fixedDeltaTime / jumpDuration;

            if (quickFalling)
            {
                jumpTime += (180f / jumpDuration) * gravityMultiplier * Time.fixedDeltaTime;
                time = Mathf.Lerp(time, 1, gravityMultiplier * Time.fixedDeltaTime);
            }
            else if (jumpTime < 90f)
            {
                jumpTime += (180f / jumpDuration) * AscendSpeed * Time.fixedDeltaTime;
                time = Mathf.Lerp(time, 0.5f, AscendSpeed * Time.fixedDeltaTime);
            }
            else
            {
                jumpTime += (180f / jumpDuration) * DescendSpeed * Time.fixedDeltaTime;
                time = Mathf.Lerp(time, 1, DescendSpeed * Time.fixedDeltaTime);
            }

            curveValue = JumpCurve.Evaluate(time);
            float position = jumpHeight * Mathf.Sin(Mathf.Deg2Rad * jumpTime);

            m_PlayerData.m_LaneRunner.motion.offset.y = Mathf.Lerp(m_PlayerData.m_LaneRunner.motion.offset.y, m_PlayerData.m_DefaultYOffset + position, curveValue);
        }

        public override void UpdateState() { }
        public override void InActiveUpdate() { }
    }


}
