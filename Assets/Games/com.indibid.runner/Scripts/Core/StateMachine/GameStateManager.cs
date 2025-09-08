using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace com.indibid.runner.Core
{


    public class GameStateManager : StateManager
    {
        [SerializeField] GameStateData m_GameStateData;

        public GameStateData GameStateData { get => m_GameStateData; set => m_GameStateData = value; }


        public void StartStateMachine()
        {
            m_GameStateData.m_StateManager = this.gameObject.GetComponent<StateManager>();
            states = GetComponentsInChildren<State>().ToList();
            StateInitialization();
        }

        private void StateInitialization()
        {
            foreach (var state in states)
            {
                state.Initialize(GameStateData);
            }
        }


    }
}