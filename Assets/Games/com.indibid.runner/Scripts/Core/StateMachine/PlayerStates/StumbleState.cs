using com.indibid.runner.Events;
using Dreamteck.Forever;
using UnityEngine;
using static com.indibid.runner.Types;
namespace com.indibid.runner.Core
{
    enum StumbleSide
    {
        none = 0,
        Left = 1,
        Right = 2,
    }
    public class StumbleState : PlayerState
    {
        private Progress m_StateProgress;
        private StumbleSide m_StumbleSide;
        private bool m_Activate = false;
        [SerializeField] private float m_StumbleRadius = 0.45f;
        private float m_StumbleCooldown = 3.0f;
        private float m_TimeSinceStart;
        private float m_TimeSinceLastStumble;
        private float m_StumbleRecoveryTime = 1f;
        private Vector3 leftOriginPosition;
        private Vector3 rightOriginPosition;
        public LayerMask obsatcleLayer;
        // public LayerMask obsatcleLayer;

        private bool isAlive = true;
        private PlayerStateData m_PlayerData;

        protected override void InitializePlayerState(PlayerStateData playerData)
        {
            base.InitializePlayerState(playerData);
            m_PlayerData = playerData;
            GSEventHandler.RegisterEvent<LaneRunner>(GameEvents.k_OnCharacterReady, OnCharacterReady);
        }

        private void OnCharacterReady(LaneRunner runner)
        {
            isAlive = true;
        }

        public override bool CanStart()
        {
            if (m_PlayerData.isImmortal)
            {
                return false;
            }
            // If running state is not active then return ! (We can only stumble if we are running daaa!)
            if (!m_PlayerData.m_StateManager.IsStateActive<RunningState>())
            {
                return false;
            }
            CheckStumbleType();
            return m_Activate && m_StateProgress != Progress.Active;
        }

        private void CheckIfPlayerIsAlreadyStumbled()
        {
            if (m_TimeSinceLastStumble < m_StumbleCooldown)
            {
                GSEventHandler.ExecuteEvent(GameEvents.k_OnPlayerHit, new ObstacleData(0, null));
                isAlive = false;
                return;
            }
            RunningState runningState = m_PlayerData.m_StateManager.GetActiveState<RunningState>() as RunningState;
            runningState.CancelLaneChange();
        }

        private void CheckStumbleType()
        {
            if (!isAlive) return;
            // this return the total number of obstacle that are in the radius and hit the overlap circle...
            leftOriginPosition = new Vector3(transform.position.x - m_StumbleRadius, transform.position.y + m_StumbleRadius, transform.position.z);
            Collider[] LeftObstacles = Physics.OverlapSphere(leftOriginPosition, m_StumbleRadius, obsatcleLayer);

            if (LeftObstacles.Length > 0)
            {
                m_StumbleSide = StumbleSide.Left;
                // Cancle Lane Change
                //RunningState runningState = m_PlayerData.m_StateManager.GetActiveState<RunningState>() as RunningState;
                GSEventHandler.ExecuteEvent(GameEvents.k_OnPlayerStumbled);
                m_Activate = true;
            }
            rightOriginPosition = new Vector3(transform.position.x + m_StumbleRadius, transform.position.y + m_StumbleRadius, transform.position.z);
            Collider[] RightObstacles = Physics.OverlapSphere(rightOriginPosition, m_StumbleRadius, obsatcleLayer);

            if (RightObstacles.Length > 0)
            {
                m_StumbleSide = StumbleSide.Right;
                //Cancle Lane Change
                //RunningState runningState = m_PlayerData.m_StateManager.GetActiveState<RunningState>() as RunningState;
                //runningState.CancleLaneChange();
                GSEventHandler.ExecuteEvent(GameEvents.k_OnPlayerStumbled);
                m_Activate = true;
            }
        }
        void OnDrawGizmos()
        {
            // Set the Gizmos color

            Vector3 leftOriginPosition = new Vector3(transform.position.x - m_StumbleRadius, transform.position.y + m_StumbleRadius, transform.position.z);
            Vector3 rightOriginPosition = new Vector3(transform.position.x + m_StumbleRadius, transform.position.y + m_StumbleRadius, transform.position.z);
            // Draw a wireframe sphere to represent the overlap sphere
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(leftOriginPosition, m_StumbleRadius);
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(rightOriginPosition, m_StumbleRadius);
        }

        public override bool CanStop()
        {
            if (m_TimeSinceStart > m_StumbleRecoveryTime)
            {
                m_TimeSinceStart = 0f;
                return true;
            }
            return false;
        }

        public override void InActiveUpdate()
        {
            m_TimeSinceLastStumble += Time.deltaTime;
        }

        public override void Started()
        {
            m_StateProgress = Progress.Active;
            m_PlayerData.m_PlayerAnimator.SetInteger("StumbleState", (int)m_StumbleSide);
            CheckIfPlayerIsAlreadyStumbled();
            m_TimeSinceLastStumble = 0;
            //Play Stumble Animation
        }

        public override void Stopped()
        {
            m_Activate = false;
            m_PlayerData.m_PlayerAnimator.SetInteger("StumbleState", 0);
            m_StateProgress = Progress.Completed;
        }

        public override void UpdateState()
        {
            m_TimeSinceStart += Time.deltaTime;
        }
    }
}
