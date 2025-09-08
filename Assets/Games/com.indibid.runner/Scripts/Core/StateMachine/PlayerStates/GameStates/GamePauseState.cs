using System;
using System.Collections;
using com.indibid.runner.Events;
using UnityEngine;

namespace com.indibid.runner.Core
{
    public class GamePauseState : GameState
    {
        Progress m_StateProgress = Progress.Inactive;
        GameStateData m_GameStateData;
        bool isGamePause = false;
        public bool m_DisablePauseFeature = false;


        protected override void InitializeGameState(GameStateData gameData)
        {
            m_GameStateData = gameData;
            base.InitializeGameState(gameData);
            GSEventHandler.RegisterEvent(GameEvents.k_OnGamePausedByUser, OnGamePause);
            GSEventHandler.RegisterEvent(GameEvents.k_OnGameUnpausedByUser, OnGameUnpause);
        }

        private void OnGamePause()
        {
            isGamePause = true;
            m_GameStateData.IsGamePausedByUser = true;

        }
        private void OnGameUnpause()
        {
            isGamePause = false;
            m_GameStateData.IsGamePausedByUser = false;
        }

        public override bool CanStart()
        {
            return m_StateProgress != Progress.Active && isGamePause;
        }

        public override bool CanStop()
        {
            if (m_StateProgress == Progress.Active && !isGamePause)
            {
                Debug.LogError("Game pause is active ");
                return true;
            }
            else
            {
                Debug.LogError("Game is state stop ");
                return false;
            }
        }

        public override void InActiveUpdate()
        {
        }

        public override void Started()
        {
            m_StateProgress = Progress.Active;
            Time.timeScale = 0f;
        }

        public override void Stopped()
        {
            Debug.LogError("counter view controller opened______3333______");

            UIManager.s_Instance.OpenViewController(UIConstants.k_GameStartCounterViewController);
            // GSEventHandler.ExecuteEvent<Action>(GameEvents.k_OnShowCounter, OnCounterFinishedOnResume);
            if (m_waitOnResume != null)
                StopCoroutine(m_waitOnResume);
            m_waitOnResume = StartCoroutine(HoldForSomeTime());
            m_StateProgress = Progress.Completed;
            isGamePause = false;
        }

        public override void UpdateState()
        {
        }

        Coroutine m_waitOnResume;

        void OnApplicationPause(bool pauseStatus)
        {
            if (m_GameStateData == null || m_GameStateData.IsGamePausedByUser)
                return;

            if (!m_GameStateData.m_StateManager.IsStateActive<GameStartState>())
                return;

            if (pauseStatus)
            {
                isGamePause = true;
                Debug.Log("Game is paused");
                // GSEventHandler.ExecuteEvent(GameEvents.k_OnGamePause);
                Time.timeScale = 0f;
                // Handle game pause logic here (e.g., stop timers, save progress, etc.)
            }
            else
            {

                Debug.Log("Game is resumed" + isGamePause);
                // isGamePause = false;
                // Debug.Log("Game is resumed2" + isGamePause);
                // Debug.LogError("counter view controller opened______4444______");
                Stopped();
                // UIManager.s_Instance.OpenViewController(UIConstants.k_GameStartCounterViewController);
                // if (m_waitOnResume != null)
                //     StopCoroutine(m_waitOnResume);
                // m_waitOnResume = StartCoroutine(HoldForSomeTime());
                // Handle game resume logic here (e.g., restart timers, reload resources, etc.)
            }
            // isGamePause = pauseStatus;
        }


        private void OnApplicationFocus(bool focusStatus)
        {
#if UNITY_EDITOR

            if (m_GameStateData == null)
                return;

            if (!m_GameStateData.m_StateManager.IsStateActive<GameStartState>())
                return;

            if (!focusStatus)
            {
                isGamePause = true;
                Debug.Log("Game is paused");
                // GSEventHandler.ExecuteEvent(GameEvents.k_OnGamePause);
                Time.timeScale = 0f;
                // Handle game pause logic here (e.g., stop timers, save progress, etc.)
            }
            else
            {
                isGamePause = false;
                Debug.Log("Game is resumed");
                // Debug.LogError("counter view controller opened______5555______");

                // UIManager.s_Instance.OpenViewController(UIConstants.k_GameStartCounterViewController);
                // // GSEventHandler.ExecuteEvent<Action>(GameEvents.k_OnShowCounter, OnCounterFinishedOnResume);
                // if (m_waitOnResume != null)
                //     StopCoroutine(m_waitOnResume);
                // m_waitOnResume = StartCoroutine(HoldForSomeTime());
                // GSEventHandler.ExecuteEvent<Action>(GameEvents.k_OnShowCounter, OnCounterFinishedOnResume);

                // Handle game resume logic here (e.g., restart timers, reload resources, etc.)
            }
#endif
        }

        private IEnumerator HoldForSomeTime()
        {
            Debug.Log("Call  HoldForSomeTime ");
            yield return new WaitForSecondsRealtime(0.5f);
            Debug.Log("Call  Start Counter ");
            GSEventHandler.ExecuteEvent<Action>(GameEvents.k_OnShowCountDown, OnCounterFinishedOnResume);
        }

        private void OnCounterFinishedOnResume()
        {
            Time.timeScale = 1f;
            // isGamePause = false;
        }
    }
}