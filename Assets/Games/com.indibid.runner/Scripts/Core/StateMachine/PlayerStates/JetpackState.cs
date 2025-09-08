using com.indibid.runner.Events;
using UnityEngine;
using static com.indibid.runner.Types;
namespace com.indibid.runner.Core
{
    public class JetpackState : PlayerState
    {
        bool inProgress = false;
        private Progress stateProgress;
        private float startOffset;
        private float flyTime = 10f;
        [SerializeField] private float timeSinceStart;
        [SerializeField] private float timeToAchieveHeight = 1f;
        [SerializeField] private float timeTodescend = 1f;
        PlayerStateData m_PlayerData;


        protected override void InitializePlayerState(PlayerStateData playerData)
        {
            base.InitializePlayerState(playerData);
            m_PlayerData = playerData;
            GSEventHandler.RegisterEvent<PickupType>(GameEvents.k_OnPowerUpCollected, OnPickUpCollected);

        }
        // public override void Initialize(PlayerStateData data)
        // {
        //     base.Initialize(data);
        //     GSEventHandler.RegisterEvent<PickupType>(GameEvents.k_OnPowerUpCollected, OnPickUpCollected);
        // }
        private void OnPickUpCollected(PickupType type)
        {
            if (type == PickupType.JetPack)
            {
                GSEventHandler.ExecuteEvent(GameEvents.k_OnPowerUpUIUpdate, PickupType.JetPack, flyTime, true);
                inProgress = true;
            }
        }
        public override bool CanStart()
        {
            return inProgress && stateProgress != Progress.Active;
        }

        public override bool CanStop()
        {
            if (timeSinceStart > flyTime)
            {
                timeSinceStart = 0f;
                return true;
            }
            return false;
        }

        public override void InActiveUpdate()
        {
        }



        public override void Started()
        {
            stateProgress = Progress.Active;
            startOffset = m_PlayerData.m_LaneRunner.motion.offset.y;
            m_PlayerData.m_PlayerAnimator.SetBool("JetpackState", true);
        }

        public override void Stopped()
        {
            m_PlayerData.m_PlayerAnimator.SetBool("JetpackState", false);
            stateProgress = Progress.Completed;
            inProgress = false;
            GSEventHandler.ExecuteEvent(GameEvents.k_OnPowerUpRanout, PickupType.JetPack);
        }

        public override void FixedUpdateState()
        {
            timeSinceStart += Time.deltaTime;

            if (timeSinceStart < timeToAchieveHeight)
            {
                m_PlayerData.m_LaneRunner.motion.offset.y = Mathf.Lerp(startOffset, 10, timeSinceStart / timeToAchieveHeight);
            }
            if (timeSinceStart > flyTime - timeTodescend)
            {
                m_PlayerData.m_LaneRunner.motion.offset.y = Mathf.Lerp(10, startOffset, 1 - (flyTime - timeSinceStart));
            }
        }

        public override void UpdateState()
        {
        }
    }
}
