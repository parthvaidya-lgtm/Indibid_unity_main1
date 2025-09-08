
using com.indibid.runner.activity;
using UnityEngine;

namespace com.indibid.runner.Core
{
    public class ScoreManager : MonoBehaviour
    {
        private static PlayerGameState Get_FinalGameState()
        {
            return PlayerGameStateManager.s_Instance.m_ActivityTracker.FinalGameState;
        }
        private static PlayerGameState Get_CurrentGameState()
        {
            return PlayerGameStateManager.s_Instance.m_CurrentGameState;
        }

        public static int GetTotalTimeInSeconds()
        {
            return (int)Get_FinalGameState().m_TravelDuration.TotalSeconds;
        }
        public static int GetTotalDistanceTraveled()
        {
            return (int)Get_FinalGameState().m_DistanceTravelled;
        }
        public static int GetTotalCoinsCollected()
        {
            return (int)Get_FinalGameState().m_CoinsCollected;
        }
        public static int GetPowerUpCollected()
        {
            return (int)Get_FinalGameState().m_MagnetCount + Get_FinalGameState().m_JetpackCount + Get_FinalGameState().m_ShieldCount;
        }

        public static int GetCoinsDuringPowerUp()
        {
            return PlayerGameStateManager.s_Instance.m_ActivityTracker.GetTotalCoinsCollectedWithPowerups();
        }
        public static int GetTotalNearMisses()
        {
            return (int)Get_FinalGameState().m_NearMisses;
        }
        //static int TotalJumpsAndSlides()
        // {

        // }
        //static int TotalCoinsCollectedWhilePowerUp()
        // {

        // }

        public static void ResetScore()
        {

        }
        public static int GetCurrentTimeInSeconds()
        {
            return (int)Get_CurrentGameState().m_TravelDuration.TotalSeconds;
        }
        public static int GetCurrentDistanceTraveled()
        {
            return (int)Get_CurrentGameState().m_DistanceTravelled;
        }
        public static int GetCurrentCoinsCollected()
        {
            return (int)Get_CurrentGameState().m_CoinsCollected;
        }
        public static int GetCurrentPowerUpCollected()
        {
            return (int)Get_CurrentGameState().m_MagnetCount + Get_CurrentGameState().m_JetpackCount + Get_CurrentGameState().m_ShieldCount;
        }

        public static int GetCurrentTotalNearMisses()
        {
            return (int)Get_CurrentGameState().m_NearMisses;
        }

        /// <summary>
        /// Should be called at the end of the game for final score calculation !
        /// </summary>
        /// <returns></returns>
        public static int CalculateScore()
        {
            int score = 0;

            // Base Score Calculation
            score += 10 * GetTotalTimeInSeconds();
            score += 5 * GetTotalDistanceTraveled();
            score += 20 * GetTotalCoinsCollected();
            score += 100 * GetPowerUpCollected();

            // Bonus Points
            score += 100 * GetTotalNearMisses();
            // score += 5 * (jumps + slides);
            // score += 30 * coinsDuringPowerUp;

            return score;
        }

        /// <summary>
        /// Should be called at the end of the game for final score calculation !
        /// </summary>
        /// <returns></returns>
        public static int CalculateCurrentScore()
        {
            int score = 0;

            // Base Score Calculation
            score += 10 * GetCurrentTimeInSeconds();
            score += 5 * GetCurrentDistanceTraveled();
            score += 20 * GetCurrentCoinsCollected();
            score += 100 * GetCurrentPowerUpCollected();

            // Bonus Points
            score += 100 * GetCurrentTotalNearMisses();


            return score;
        }
    }
}
