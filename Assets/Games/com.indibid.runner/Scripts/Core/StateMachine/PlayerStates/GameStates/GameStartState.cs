using System.Collections;
using System.Collections.Generic;
using com.indibid.runner.Events;
namespace com.indibid.runner.Core
{

    public class GameStartState : GameState
    {
        Progress m_StateProgress = Progress.Inactive;
        GameStateData m_GameStateData;
        bool isGameStart = false;

        protected override void InitializeGameState(GameStateData gameData)
        {
            base.InitializeGameState(gameData);
            GSEventHandler.RegisterEvent(GameEvents.k_OnGameStart, OnGameStart);
            GSEventHandler.RegisterEvent(GameEvents.k_OnGamePause, OnGamePause);
        }


        private void OnGameStart()
        {
            isGameStart = true;
        }

        private void OnGamePause()
        {
            isGameStart = false;
        }
        public override bool CanStart()
        {
            return m_StateProgress != Progress.Active && isGameStart;
        }

        public override bool CanStop()
        {
            return m_StateProgress == Progress.Active && !isGameStart;
        }

        public override void InActiveUpdate()
        {

        }

        public override void Started()
        {
            m_StateProgress = Progress.Active;
        }

        public override void Stopped()
        {
            m_StateProgress = Progress.Completed;
            isGameStart = false;
        }

        public override void UpdateState()
        {

        }

    }
}
