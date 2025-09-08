
using com.indibid.runner.Events;
using UnityEngine;
using static com.indibid.runner.Types;
namespace com.indibid.runner.Core
{
    public class MagneticState : PlayerState
    {
        bool inProgress = false;
        private Progress stateProgress;
        private float timeSinceStart;
        private float durationTime = 10f;
        private float magnetRadius = 8;
        PlayerStateData m_PlayerData;
        private bool isPlayerDied;
        [SerializeField] private LayerMask m_CoinLayerMask;
        [SerializeField] ParticleSystem m_MagnetParticlePrefab;
        protected override void InitializePlayerState(PlayerStateData playerData)
        {
            base.InitializePlayerState(playerData);
            m_PlayerData = playerData;
            GSEventHandler.RegisterEvent<PickupType>(GameEvents.k_OnPowerUpCollected, OnPickUpCollected);
            GSEventHandler.RegisterEvent(GameEvents.k_OnPlayerDied, OnPlayerDied);

        }

        private void OnPlayerDied()
        {
            if (!m_PlayerData.m_StateManager.IsStateActive<MagneticState>()) return;
            isPlayerDied = true;
        }

        // public override void Initialize(PlayerStateData data)
        // {
        //     base.Initialize(data);
        //     GSEventHandler.RegisterEvent<PickupType>(GameEvents.k_OnPowerUpCollected, OnPickUpCollected);
        // }
        private void OnPickUpCollected(PickupType type)
        {
            if (type == PickupType.Magnet)
            {
                timeSinceStart=0;
                GSEventHandler.ExecuteEvent(GameEvents.k_OnPowerUpUIUpdate, PickupType.Magnet, durationTime, true);
                inProgress = true;
                m_MagnetParticlePrefab.gameObject.SetActive(true);
            }
        }
        public override bool CanStart()
        {
            return inProgress && stateProgress != Progress.Active;
        }
        public override void Started()
        {
            stateProgress = Progress.Active;
        }
        public override void UpdateState()
        {
            timeSinceStart += Time.deltaTime;
            AttractCoins();
        }
        private void AttractCoins()
        {
            Collider[] coins = Physics.OverlapSphere(transform.position, magnetRadius, m_CoinLayerMask);
            foreach (Collider coin in coins)
            {
                coin.GetComponent<CoinAnimator>().StartMoving(transform, 10);
            }
        }
        public override bool CanStop()
        {
            if (timeSinceStart > durationTime || isPlayerDied)
            {
                timeSinceStart = 0f;
                return true;
            }
            return false;
        }
        public override void Stopped()
        {
            stateProgress = Progress.Completed;
            inProgress = false;
            isPlayerDied = false;
            m_MagnetParticlePrefab.gameObject.SetActive(false);
            GSEventHandler.ExecuteEvent(GameEvents.k_OnPowerUpRanout, PickupType.Magnet);
        }
        public override void InActiveUpdate()
        {
        }
    }
}
