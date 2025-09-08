using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace com.indibid.runner.activity
{
    [System.Serializable]
    public class PlayerGameState
    {
        public TimeSpan m_TravelDuration;
        public float m_DistanceTravelled;
        public int m_CoinsCollected;
        public bool m_JetpackActive;
        public bool m_MagnetActive;
        public bool m_ShieldActive;
        public int m_JetpackCount;
        public int m_MagnetCount;
        public int m_ShieldCount;
        public int m_NearMisses;

        public bool AnyPowerupActive => m_JetpackActive || m_MagnetActive || m_ShieldActive;
    }

    public static class PlayerGameStateExtensions
    {
        public static PlayerGameState Clone(this PlayerGameState playerGameState)
        {
            return new PlayerGameState()
            {
                m_CoinsCollected = playerGameState.m_CoinsCollected,
                m_DistanceTravelled = playerGameState.m_DistanceTravelled,
                m_JetpackActive = playerGameState.m_JetpackActive,
                m_MagnetActive = playerGameState.m_MagnetActive,
                m_ShieldActive = playerGameState.m_ShieldActive,
                m_JetpackCount = playerGameState.m_JetpackCount,
                m_MagnetCount = playerGameState.m_MagnetCount,
                m_NearMisses = playerGameState.m_NearMisses,
                m_ShieldCount = playerGameState.m_ShieldCount,
                m_TravelDuration = playerGameState.m_TravelDuration
            };
        }
    }
}