using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace com.indibid.runner.Core
{

    public class StateManager : MonoBehaviour // this sould have been a base class !
    {
        // [SerializeField] PlayerStateData m_PlayerStateData;
        // [SerializeField] GameStateData m_GameStateData;
        public List<State> states = new List<State>();

        public List<State> activeState = new List<State>();

        public List<State> ActiveState { get => activeState; set => activeState = value; }

        // public PlayerStateData PlayerStateData { get => m_PlayerStateData; set => m_PlayerStateData = value; }
        // public GameStateData GameStateData { get => m_GameStateData; set => m_GameStateData = value; }

        // public void StartStateMachine()
        // {
        //     Application.runInBackground = true;
        //     states = GetComponentsInChildren<State>().ToList();
        //     StateInitialization();
        // }

        // private void StateInitialization()
        // {
        //     foreach (var state in states)
        //     {
        //         switch (state.stateType)
        //         {
        //             case StateType.Player:
        //                 // state.Initialize(PlayerStateData);
        //                 break;
        //             case StateType.Game:
        //                 // state.Initialize(GameStateData);
        //                 break;
        //         }
        //     }
        // }

        private void Update()
        {
            CanStartState();
            UpdateState();
            CanStopState();
            InactiveUpdateState();
        }
        private void FixedUpdate()
        {
            FixedUpdateState();
        }

        private void FixedUpdateState()
        {
            foreach (var state in ActiveState)
            {
                state.FixedUpdateState();
            }
        }

        private void InactiveUpdateState()
        {
            foreach (var state in states)
            {
                if (!ActiveState.Contains(state))
                    state.InActiveUpdate();
            }
        }

        private void CanStopState()
        {
            for (int i = ActiveState.Count - 1; i >= 0; i--)
            {
                State state = ActiveState[i];
                if (state.CanStop())
                {
                    state.Stopped();
                    ActiveState.Remove(state);
                }
            }
        }

        private void UpdateState()
        {
            foreach (var state in ActiveState)
            {
                state.UpdateState();
            }
        }

        private void CanStartState()
        {
            foreach (var state in states)
            {
                if (state.CanStart())
                {
                    state.Started();
                    ActiveState.Add(state);
                }
            }
        }


        public IEnumerator WaitForStateToFinish<T>(System.Action onComplete) where T : State
        {
            // Wait until the specified state (JumpState in this case) is no longer in activeStates
            while (IsStateActive<T>())
            {
                yield return null; // Wait for the next frame
            }

            // Once the state is no longer active, execute the action
            onComplete.Invoke();
        }
        public State GetActiveState<T>() where T : State
        {
            // Wait until the specified state (JumpState in this case) is no longer in activeStates
            if (IsStateActive<T>())
            {
                foreach (var state in activeState)
                {
                    if (state is T)
                    {
                        return state;
                    }
                }
            }
            else
            {
                throw new ArgumentException("Ability not active");
            }
            return null;

            // Once the state is no longer active, execute the action;
        }

        // Helper method to check if a particular state is active
        public bool IsStateActive<T>() where T : State
        {
            foreach (var state in activeState)
            {
                if (state is T)
                {
                    return true;
                }
            }
            return false;
        }

    }
}
