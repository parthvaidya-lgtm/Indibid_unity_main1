using com.indibid.runner.Core;
using com.indibid.runner.Events;
using Unity.VisualScripting;
using UnityEngine;
namespace com.indibid.runner
{
    //Activate and deactivates different elements WRT difficulty.
    public class DifficultyManagerElement : MonoBehaviour
    {
        ObstacleController m_ObstacleManager;

        public Difficulty ParentTileDifficulty { get => m_ObstacleManager.TileDifficulty; set => m_ObstacleManager.TileDifficulty = value; }

        public bool m_ShouldEnabledInEasy = false;
        public bool m_ShouldEnabledInMedium = false;
        public bool m_ShouldEnabledInHard = false;
        public bool m_ShouldEnableInPractice = false;

        void Awake()
        {
            m_ObstacleManager = GetComponentInParent<ObstacleController>();
            GSEventHandler.RegisterEvent<GameMode>(GameEvents.k_OnGameModeChanged, OnGameModeChanged);
            GSEventHandler.RegisterEvent(GameEvents.k_OnCountDownFinished, CheckState);
        }
        void OnEnable()
        {
            CheckState();
        }

        private void CheckState()
        {
            CheckDifficulty();
            CheckGameMode();
        }

        void OnDisable()
        {
            // GSEventHandler.UnregisterEvent<GameMode>(GameEvents.k_OnGameModeChanged, OnGameModeChanged);
        }

        private void OnGameModeChanged(GameMode mode)
        {
            CheckDifficulty();
            CheckGameMode();
        }

        private void CheckDifficulty()
        {
            ParentTileDifficulty = m_ObstacleManager.TileDifficulty;
            switch (ParentTileDifficulty)
            {
                case Difficulty.Easy:
                    gameObject.SetActive(m_ShouldEnabledInEasy);
                    break;
                case Difficulty.Medium:
                    gameObject.SetActive(m_ShouldEnabledInMedium);
                    break;
                case Difficulty.Hard:
                    gameObject.SetActive(m_ShouldEnabledInHard);
                    break;

            }
        }
        void OnDestroy()
        {
            GSEventHandler.UnregisterEvent<GameMode>(GameEvents.k_OnGameModeChanged, OnGameModeChanged);
            GSEventHandler.UnregisterEvent(GameEvents.k_OnCountDownFinished, CheckState);
        }

        void CheckGameMode()
        {
            if (GameManager.s_Instance.GetGameDataModel().gameMode == GameMode.Practice)
            {
                if (!m_ShouldEnableInPractice)
                    gameObject.SetActive(false);
            }
        }
    }
}
