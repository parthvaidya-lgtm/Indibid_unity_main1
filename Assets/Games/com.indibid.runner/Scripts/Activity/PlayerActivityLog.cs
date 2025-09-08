using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace com.indibid.runner.activity
{
    public class PlayerActivityLog
    {
        public List<PlayerActivity> m_Log = new List<PlayerActivity>();
        private PlayerActivity m_PlayerDiedActivity;

        #region Properties
        public PlayerGameState FinalGameState
        {
            get
            {
                return m_PlayerDiedActivity?.m_PlayerGameState;
            }
            set
            {
                m_PlayerDiedActivity.m_PlayerGameState = value;
            }
        }

        public TimeSpan TotalTravelDuration => FinalGameState.m_TravelDuration;
        public float TotalDistanceTravelled => FinalGameState.m_DistanceTravelled;
        public int TotalCoinsCollected => FinalGameState.m_CoinsCollected;
        public int TotalJetpacksUsed => FinalGameState.m_JetpackCount;
        public int TotalMagnetsUsed => FinalGameState.m_MagnetCount;
        public int TotalShieldsUsed => FinalGameState.m_ShieldCount;
        public int NearMisses => FinalGameState.m_NearMisses;
        #endregion


        public void ResetGameState()
        {
            // if (FinalGameState != null)
            // {
            FinalGameState = new PlayerGameState();
            ClearLogEntries();
            // }
            // else
            // {
            //     Debug.LogError("Player Has Not Died Yet!");
            // }
        }


        #region Methods
        public void LogActivity(PlayerActivity playerActivity)
        {
            m_Log.Add(playerActivity);

            if (playerActivity.m_ActivityType == PlayerActivityType.PlayerDied)
                m_PlayerDiedActivity = playerActivity;
        }
        public void ClearLogEntries()
        {
            m_Log.Clear();
        }


        public int GetTotalCoinsCollectedWithJetpackActive()
        {
            return CalculateCoinsDuringPowerUp(PlayerActivityType.JetpackActivated, PlayerActivityType.JetpackDeactivated);
        }

        public int GetTotalCoinsCollectedWithMagnetActive()
        {
            return CalculateCoinsDuringPowerUp(PlayerActivityType.MagnetActivated, PlayerActivityType.MagnetDeactivated);
        }

        public int GetTotalCoinsCollectedWithShieldActive()
        {
            return CalculateCoinsDuringPowerUp(PlayerActivityType.ShieldActivated, PlayerActivityType.ShieldDeactivated);
        }

        private int CalculateCoinsDuringPowerUp(PlayerActivityType activationType, PlayerActivityType deactivationType)
        {
            int totalCoinsWithPowerUp = 0;
            int coinsAtPowerUpActivation = 0;
            bool powerUpIsActive = false;

            foreach (var activity in m_Log)
            {
                if (activity.m_ActivityType == activationType)
                {
                    powerUpIsActive = true;
                    coinsAtPowerUpActivation = activity.m_PlayerGameState.m_CoinsCollected;
                }
                else if (activity.m_ActivityType == deactivationType)
                {
                    if (powerUpIsActive)
                    {
                        totalCoinsWithPowerUp += activity.m_PlayerGameState.m_CoinsCollected - coinsAtPowerUpActivation;
                        powerUpIsActive = false;
                    }
                }
            }

            // In case the power-up is still active when the player dies, consider the coins collected till death
            if (powerUpIsActive && m_PlayerDiedActivity != null)
            {
                totalCoinsWithPowerUp += m_PlayerDiedActivity.m_PlayerGameState.m_CoinsCollected - coinsAtPowerUpActivation;
            }

            return totalCoinsWithPowerUp;
        }

        // Coins Collected With Power-ups Active
        public int GetTotalCoinsCollectedWithPowerups()
        {
            int totalCoinsWithPowerups = 0;
            int previousCoins = 0;
            bool anyPowerupActive = false;

            foreach (var activity in m_Log)
            {
                if (activity.m_PlayerGameState.AnyPowerupActive)
                {
                    if (!anyPowerupActive)
                    {
                        previousCoins = activity.m_PlayerGameState.m_CoinsCollected;
                    }
                    anyPowerupActive = true;
                }
                else if (anyPowerupActive)
                {
                    totalCoinsWithPowerups += activity.m_PlayerGameState.m_CoinsCollected - previousCoins;
                    anyPowerupActive = false;
                }
            }

            // In case the player dies with power-ups still active
            if (anyPowerupActive && m_PlayerDiedActivity != null)
            {
                totalCoinsWithPowerups += m_PlayerDiedActivity.m_PlayerGameState.m_CoinsCollected - previousCoins;
            }

            return totalCoinsWithPowerups;
        }

        //Time Spent with Power-ups Active
        public TimeSpan GetTotalTimeWithPowerupsActive()
        {
            TimeSpan totalTimeWithPowerups = TimeSpan.Zero;
            DateTime? powerupStartTime = null;

            foreach (var activity in m_Log)
            {
                bool anyPowerupActive = activity.m_PlayerGameState.AnyPowerupActive;

                if (anyPowerupActive)
                {
                    // If we haven't already started tracking, mark the start time
                    if (powerupStartTime == null)
                    {
                        powerupStartTime = activity.m_Timestamp;
                    }
                }
                else
                {
                    // If no power-up is active, close the previous period if it was open
                    if (powerupStartTime.HasValue)
                    {
                        totalTimeWithPowerups += activity.m_Timestamp - powerupStartTime.Value;
                        powerupStartTime = null;
                    }
                }
            }

            // If player dies with power-ups active, include the final duration
            if (powerupStartTime.HasValue && m_PlayerDiedActivity != null)
            {
                totalTimeWithPowerups += m_PlayerDiedActivity.m_Timestamp - powerupStartTime.Value;
            }

            return totalTimeWithPowerups;
        }



        #endregion
    }

    public class PlayerActivity
    {
        public PlayerActivityType m_ActivityType;
        public DateTime m_Timestamp;
        public PlayerGameState m_PlayerGameState;
    }

    public enum PlayerActivityType
    {
        DistanceTravelled,
        CoinCollected,
        JetpackActivated,
        JetpackDeactivated,
        MagnetActivated,
        MagnetDeactivated,
        ShieldActivated,
        ShieldDeactivated,
        NearMiss,
        PlayerDied
    }
}