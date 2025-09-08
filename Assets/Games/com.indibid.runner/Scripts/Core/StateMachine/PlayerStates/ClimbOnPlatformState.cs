using com.indibid.runner.Events;
using UnityEngine;
using com.indibid.runner;
using System.Collections;
using System;
using Cinemachine;
using static com.indibid.runner.Types;
namespace com.indibid.runner.Core
{
    public enum ClimbOnPlatformState
    {
        OnRamp = 0,
        OnPlatform = 1,
        GettingOff = 2,
        OnGround = 3,
    }
    public class ClimbOnPlatform : PlayerState
    {
        private const float platformLerpValue = 0.001f;
        public float rayLength = 1.5f;   // Length of the ray (distance to check below the player)
        public LayerMask groundLayer;    // Layer to identify what counts as ground
        public LayerMask platformLayer;    // Layer to identify what counts as ground
        float startOffset;
        float initialOffset;

        float m_InitialSpeed = 20f;
        private Rigidbody m_PlayerRigidBody;
        public bool m_OnPlatform = true;
        bool m_OnRampHit = false;
        float rampHeight = 3.2f;
        float rampLength = 10;
        bool m_PlatformHasRamp = false;

        public float speedOffsetRatio = 0.01f;
        public float distanceTraveled;
        public float timePassed;
        public Vector3 startPosition;

        float raycastDistance = 2.5f;
        public float alignmentSpeed = 10f;

        float startTime = 0f;
        float decendTime = 0.2f;

        JumpState m_JumpState;
        private Cinemachine3rdPersonFollow m_CinemachineFollow;
        [SerializeField] private float m_CameraInitialYOffset;
        PlayerStateData m_PlayerData;

        public ClimbOnPlatformState m_State = ClimbOnPlatformState.OnGround;


        protected override void InitializePlayerState(PlayerStateData playerData)
        {
            base.InitializePlayerState(playerData);
            m_PlayerData = playerData;
            initialOffset = m_PlayerData.m_LaneRunner.motion.offset.y;
            GSEventHandler.RegisterEvent<ObstacleData>(GameEvents.k_OnPlayerHit, OnPlayerHit);
            m_PlayerRigidBody = GetComponent<Rigidbody>();
            m_JumpState = GetComponent<JumpState>();
            m_CinemachineFollow = m_PlayerData.m_VirtualCameraTarget.GetCinemachineComponent<Cinemachine3rdPersonFollow>();

        }

        private void OnPlayerHit(ObstacleData data)
        {
            m_PlayerData.m_DefaultYOffset = initialOffset;
            Deactivate();
        }

        public override void Started()
        {
            m_InitialSpeed = m_PlayerData.m_LaneRunner.followSpeed;
            startOffset = m_PlayerData.m_LaneRunner.motion.offset.y;
            startPosition = transform.position;
            m_OnRampHit = false;
            m_CameraInitialYOffset = m_VirtualCameraTarget.transform.position.y;
        }

        private void OnRampHit(float height, float length)
        {
            m_CinemachineFollow.Damping.y = 1.3f;
            m_OnRampHit = true;
            m_OnPlatform = true;
            rampHeight = height;
            rampLength = length;
            m_PlatformHasRamp = true;
            m_State = ClimbOnPlatformState.OnRamp;
        }
        // public override void UpdateState()
        // {
        //     //HandlePlatformTraversal();
        // }
        private void HandleRampTraversal()
        {
            RaycastHit hit;
            //Cast a ray downwards to detect ramps
            if (Physics.Raycast(transform.position + new Vector3(0, 1, 0.8f) * 0.5f, Vector3.down, out hit, raycastDistance, groundLayer, QueryTriggerInteraction.Collide))
            {
                OnRampHit(2.8f, 10);
            }
            // float sphereRadius = 0.5f; // Adjust the radius as needed
            // if (Physics.SphereCast(
            //         transform.position + new Vector3(0, 1, 0.8f) * 0.5f,
            //         sphereRadius,
            //         Vector3.down,
            //         out hit,
            //         raycastDistance,
            //         groundLayer,
            //         QueryTriggerInteraction.Collide))
            // {
            //     OnRampHit(2.8f, 10);
            // }
        }
        private void HandlePlatformTraversal()
        {
            RaycastHit hit;
            // Cast a ray downwards to detect ramps
            if (Physics.Raycast(transform.position + new Vector3(0, 3, 0.2f), Vector3.down, out hit, raycastDistance, platformLayer, QueryTriggerInteraction.Collide))
            {
                ElevatedPlatform elevatedPlatform = null;
                hit.collider.TryGetComponent<ElevatedPlatform>(out elevatedPlatform);
                if (elevatedPlatform == null)
                {
                    elevatedPlatform = GetComponentInParent<ElevatedPlatform>();
                }
                if (m_State != ClimbOnPlatformState.OnRamp && elevatedPlatform != null)
                {
                    m_OnRampHit = true;
                    m_OnPlatform = true;
                    // Ramp Data !!!
                    rampHeight = elevatedPlatform.PlatformHeight;
                    rampLength = 0.001f;//elevatedPlatform.RampLength;
                    m_PlatformHasRamp = elevatedPlatform.HasRamp;
                    startOffset = m_PlayerData.m_LaneRunner.motion.offset.y;
                    // State management !
                    m_JumpState.forceStop = true;
                    m_State = ClimbOnPlatformState.OnPlatform;
                }
            }
        }
        public override void FixedUpdateState()
        {

        }

        public override void UpdateState()
        {
            distanceTraveled += transform.position.z - startPosition.z;
            startPosition = transform.position;
            float SpeedOffset = 0; //(m_PlayerRigidBody.velocity.z - 20) * speedOffsetRatio;
            if (m_State == ClimbOnPlatformState.GettingOff) // jump state is not active !
            {
                startTime += Time.deltaTime;
                m_PlayerData.m_LaneRunner.motion.offset.y = Mathf.Lerp(rampHeight, initialOffset, startTime / decendTime);
                if (m_PlayerData.m_LaneRunner.motion.offset.y <= initialOffset)
                {
                    m_State = ClimbOnPlatformState.OnGround;
                    startTime = 0f;
                    m_PlayerData.m_DefaultYOffset = Mathf.Lerp(rampHeight, initialOffset, 1);
                }
                return;

            }

            if (distanceTraveled < rampLength)
            {
                if (m_PlatformHasRamp)
                {
                    m_PlayerData.m_LaneRunner.motion.offset.y = Mathf.Lerp(startOffset, rampHeight, distanceTraveled / rampLength) + SpeedOffset;
                    m_PlayerData.m_DefaultYOffset = Mathf.Lerp(startOffset, rampHeight, distanceTraveled / rampLength) + SpeedOffset;
                }
                else
                {
                    timePassed += Time.deltaTime;
                    m_PlayerData.m_LaneRunner.motion.offset.y = Mathf.Lerp(startOffset, rampHeight, timePassed / platformLerpValue);
                    m_PlayerData.m_DefaultYOffset = Mathf.Lerp(startOffset, rampHeight, timePassed / platformLerpValue);
                    if (timePassed > platformLerpValue)
                    {
                        m_PlayerData.m_LaneRunner.motion.offset.y = rampHeight;
                        m_PlayerData.m_DefaultYOffset = rampHeight;
                    }

                }
            }
            else if (!m_PlayerData.m_StateManager.ActiveState.Contains(m_JumpState))
            {
                //m_LaneRunner.followSpeed = m_InitialSpeed;
                m_State = ClimbOnPlatformState.OnPlatform;
                if (timePassed > platformLerpValue)
                {
                    m_PlayerData.m_LaneRunner.motion.offset.y = rampHeight;
                    m_PlayerData.m_DefaultYOffset = rampHeight;
                }
            }
        }
        void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent<ElevatedPlatform>(out var elv))
            {
                if (m_PlayerData.m_StateManager.IsStateActive<JumpState>())
                {
                    StartCoroutine(DeactivateCo());
                    return;
                }
                Deactivate();
            }
        }

        private void Deactivate()
        {
            m_OnPlatform = false;
            m_State = ClimbOnPlatformState.GettingOff;
        }
        IEnumerator DeactivateCo()
        {
            yield return m_PlayerData.m_StateManager.WaitForStateToFinish<JumpState>(Deactivate);
        }

        public override bool CanStart()
        {

            if (m_PlayerData.isImmortal)
            {
                return false;
            }
            // if (!m_PlayerData.m_StateManager.ActiveState.Contains(this))
            // {
            //     HandleRampTraversal();
            //     HandlePlatformTraversal();
            // }
            return m_OnRampHit;
        }
        void FixedUpdate()
        {
            if (m_PlayerData == null)
            {
                return;
            }
            if (!m_PlayerData.m_StateManager.ActiveState.Contains(this))
            {
                HandleRampTraversal();
                HandlePlatformTraversal();
            }
        }
        public override bool CanStop()
        {
            if (m_PlayerData.m_StateManager.IsStateActive<IdleState>())
            {
                return true;
            }
            return (m_State == ClimbOnPlatformState.OnGround);
        }
        public override void InActiveUpdate()
        {
            // HandlePlatformTraversal();
            // DebugRay();
        }
        private void DebugRay()
        {
            Vector3 rayOrigin = transform.position + new Vector3(0, 1, 0.8f) * 0.5f;//new Vector3(transform.position.x, transform.position.y + 1, transform.position.z);
            Vector3 rayDirection = Vector3.down;
            Debug.DrawRay(rayOrigin, rayDirection * rayLength, Color.blue);
        }
        public override void Stopped()
        {
            m_PlayerData.m_DefaultYOffset = initialOffset;
            // m_PlayerStateManager.m_DefaultYOffset = initialOffset;
            m_PlayerData.m_LaneRunner.motion.offset.y = m_PlayerData.m_DefaultYOffset;
            distanceTraveled = 0;
            timePassed = 0;
            StartCoroutine(ResetCamera());
        }

        IEnumerator ResetCamera()
        {
            yield return new WaitUntil(CheckingCameraOffset);
            if (m_CinemachineFollow.Damping.y != 20) m_CinemachineFollow.Damping.y = 20;
        }

        private bool CheckingCameraOffset()
        {
            return m_PlayerData.m_VirtualCameraTarget.transform.position.y <= m_CameraInitialYOffset;
        }
    }
}
