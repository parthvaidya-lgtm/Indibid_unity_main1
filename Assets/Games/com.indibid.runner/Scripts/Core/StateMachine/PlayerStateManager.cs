using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace com.indibid.runner.Core
{
    public class PlayerStateManager : StateManager
    {
        [SerializeField] PlayerStateData m_PlayerStateData;

        public PlayerStateData PlayerStateData { get => m_PlayerStateData; set => m_PlayerStateData = value; }

        public void StartStateMachine()
        {
            m_PlayerStateData.m_StateManager = this.gameObject.GetComponent<StateManager>();
            states = GetComponentsInChildren<State>().ToList();
            StateInitialization();
        }

        private void StateInitialization()
        {
            foreach (var state in states)
            {
                state.Initialize(PlayerStateData);
            }
        }

    }
}
