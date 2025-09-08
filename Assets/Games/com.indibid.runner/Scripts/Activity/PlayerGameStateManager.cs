using System;
using System.Collections;
using System.Collections.Generic;
using com.indibid.runner.Events;
using Unity.VisualScripting;
using UnityEngine;
using static com.indibid.runner.Types;

namespace com.indibid.runner.activity
{
    public class PlayerGameStateManager : MonoBehaviour
    {
        public static PlayerGameStateManager s_Instance;
        public PlayerGameState m_CurrentGameState = new PlayerGameState();
        private DateTime m_RunningStartTime;
        public PlayerActivityLog m_ActivityTracker = new PlayerActivityLog();

        private void Awake()
        {
            if (!s_Instance)
            {
                s_Instance = this;
                //Subscribe to: OnPlayerStartedRunning, OnDistanceTravelled, OnCoinCollected, OnJetpackToggled, OnMagnetToggled, OnShieldToggled, OnPlayerDied, OnNearMiss
            }
            else
            {
                Destroy(this);
            }
            GSEventHandler.RegisterEvent(GameEvents.k_OnCoinCollected, OnCoinCollected);
            GSEventHandler.RegisterEvent(GameEvents.k_OnPlayerStartedRunning, OnPlayerStartedRunning);
            GSEventHandler.RegisterEvent<float>(GameEvents.k_OnDistanceTravelled, OnDistanceTravelled);
            GSEventHandler.RegisterEvent<PickupType>(GameEvents.k_OnPowerUpCollected, OnPowerUpCollected);
            GSEventHandler.RegisterEvent<PickupType>(GameEvents.k_OnPowerUpRanout, OnPowerUpRanout);
            GSEventHandler.RegisterEvent(GameEvents.k_OnPlayerDied, OnPlayerDied);
            GSEventHandler.RegisterEvent(GameEvents.k_OnGameRestart, ResetGameState);
            GSEventHandler.RegisterEvent(GameEvents.k_OnPlayerStumbled, OnPlayerStumbled);
        }

        private void OnPlayerStumbled()
        {
            OnNearMiss();
        }

        private void OnPowerUpCollected(PickupType type)
        {

            switch (type)
            {
                case PickupType.Coin:
                    break;
                case PickupType.JetPack:
                    OnJetpackToggled(true);
                    break;
                case PickupType.HighJump:

                    break;
                case PickupType.Magnet:
                    OnMagnetToggled(true);
                    break;
                case PickupType.Invincibility:
                    OnShieldActivated(true);
                    break;
            }
        }
        private void OnPowerUpRanout(PickupType type)
        {
            switch (type)
            {
                case PickupType.Coin:
                    break;
                case PickupType.JetPack:
                    OnJetpackToggled(false);
                    break;
                case PickupType.HighJump:

                    break;
                case PickupType.Magnet:
                    OnMagnetToggled(false);
                    break;
                case PickupType.Invincibility:
                    OnShieldActivated(false);
                    break;
            }
        }

        void Start()
        {
        }

        private void OnPlayerStartedRunning()
        {
            m_RunningStartTime = DateTime.Now;
            //   Debug.Log("Start Time => " + m_RunningStartTime.Second);
        }

        private void OnDistanceTravelled(float distance)
        {
            if (distance > 0)
            {
                m_CurrentGameState.m_DistanceTravelled += distance;
                LogActivity(PlayerActivityType.DistanceTravelled);
            }
        }

        private void OnCoinCollected()
        {
            m_CurrentGameState.m_CoinsCollected++;
            LogActivity(PlayerActivityType.CoinCollected);
        }

        private void OnJetpackToggled(bool toggle)
        {
            m_CurrentGameState.m_JetpackActive = toggle;

            if (toggle)
            {
                m_CurrentGameState.m_JetpackCount++;
                LogActivity(PlayerActivityType.JetpackActivated);
            }
            else LogActivity(PlayerActivityType.JetpackDeactivated);
        }

        private void OnMagnetToggled(bool toggle)
        {
            m_CurrentGameState.m_MagnetActive = toggle;

            if (toggle)
            {
                m_CurrentGameState.m_MagnetCount++;
                LogActivity(PlayerActivityType.MagnetActivated);
            }
            else LogActivity(PlayerActivityType.MagnetDeactivated);
        }

        private void OnShieldActivated(bool toggle)
        {
            m_CurrentGameState.m_ShieldActive = toggle;

            if (toggle)
            {
                m_CurrentGameState.m_ShieldCount++;
                LogActivity(PlayerActivityType.ShieldActivated);
            }
            else LogActivity(PlayerActivityType.ShieldDeactivated);
        }

        private void OnNearMiss()
        {
            m_CurrentGameState.m_NearMisses++;
            LogActivity(PlayerActivityType.NearMiss);
        }

        private void OnPlayerDied()
        {
            LogActivity(PlayerActivityType.PlayerDied);
        }


        private void LogActivity(PlayerActivityType activityType)
        {
            m_ActivityTracker.LogActivity(new PlayerActivity()
            {
                m_ActivityType = activityType,
                m_Timestamp = DateTime.Now,
                m_PlayerGameState = m_CurrentGameState.Clone()
            });
        }

        private void FixedUpdate()
        {
            m_CurrentGameState.m_TravelDuration = DateTime.Now.Subtract(m_RunningStartTime);

            // if()
        }
        void ResetGameState()
        {
            m_ActivityTracker.ResetGameState();
            m_CurrentGameState = new PlayerGameState();

        }
        void OnDestroy()
        {

            GSEventHandler.UnregisterEvent(GameEvents.k_OnCoinCollected, OnCoinCollected);
            GSEventHandler.UnregisterEvent(GameEvents.k_OnPlayerStartedRunning, OnPlayerStartedRunning);
            GSEventHandler.UnregisterEvent<float>(GameEvents.k_OnDistanceTravelled, OnDistanceTravelled);
            GSEventHandler.UnregisterEvent<PickupType>(GameEvents.k_OnPowerUpCollected, OnPowerUpCollected);
            GSEventHandler.UnregisterEvent<PickupType>(GameEvents.k_OnPowerUpRanout, OnPowerUpRanout);
            GSEventHandler.UnregisterEvent(GameEvents.k_OnPlayerDied, OnPlayerDied);
            GSEventHandler.UnregisterEvent(GameEvents.k_OnGameRestart, ResetGameState);
            GSEventHandler.RegisterEvent(GameEvents.k_OnPlayerStumbled, OnPlayerStumbled);

        }
    }
}