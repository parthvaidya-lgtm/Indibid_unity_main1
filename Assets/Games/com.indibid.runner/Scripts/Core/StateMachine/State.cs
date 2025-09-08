using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using Dreamteck.Forever;
using UnityEngine;



namespace com.indibid.runner.Core
{
    [System.Serializable]
    public class PlayerStateData : StateData
    {
        public CinemachineVirtualCamera m_VirtualCameraTarget;
        public Animator m_PlayerAnimator;
        public Transform m_PlayerTransform;
        public LaneRunner m_LaneRunner;
        public CapsuleCollider m_Collider;
        public float m_DefaultYOffset = 0f;
        public bool m_IsGrounded = false;
        public bool isImmortal = false;
    }

    [System.Serializable]
    public class GameStateData : StateData
    {
        public int GameScore;
        public int CurrentLevel;
        public bool IsPaused;
        public bool IsGamePausedByUser;
    }

    public class StateData
    {
        internal StateManager m_StateManager;

        // Common state data, if needed, can be placed here
    }
    public enum Progress
    {
        Inactive = 0,
        Active = 1,
        Completed = 2,
    }


    public enum StateType
    {
        Player, Game
    }


    public abstract class State : MonoBehaviour
    {
        public StateType stateType;
        protected StateData stateData; // Reference to StateData, can be PlayerStateData or GameStateData
        [HideInInspector] public CinemachineVirtualCamera m_VirtualCameraTarget;
        /// <summary>
        /// Initialization for the state with flexible data type.
        /// </summary>
        public abstract void Initialize(StateData data);
        // public virtual void Initialize(StateData data)
        // {
        //     stateData = data;

        //     if (data is PlayerStateData playerData)
        //     {
        //         InitializePlayerState(playerData);
        //     }
        //     else if (data is GameStateData gameData)
        //     {
        //         InitializeGameState(gameData);
        //     }
        // }

        protected virtual void InitializePlayerState(PlayerStateData playerData)
        {
            m_VirtualCameraTarget = playerData.m_VirtualCameraTarget;
            // Set player-specific variables here
        }

        protected virtual void InitializeGameState(GameStateData gameData)
        {
            // Set game-specific variables here
        }

        /// <summary>
        /// for checking the start condition of a state.
        /// </summary>
        /// <returns></returns>
        public abstract bool CanStart();
        /// <summary>
        /// called when a state is entered.
        /// </summary>
        public abstract void Started();
        /// <summary>
        /// called when the state is active.
        /// </summary>
        public abstract void UpdateState();
        /// <summary>
        /// called when the ability is inactive can be used to manage the cooldown timers
        /// </summary>
        public abstract void InActiveUpdate();
        /// <summary>
        /// contains the stop condition for the state
        /// </summary>
        /// <returns></returns>
        public abstract bool CanStop();
        /// <summary>
        /// called after the state is stopped.
        /// </summary>
        public abstract void Stopped();
        /// <summary>
        /// called when the state is active.
        /// </summary>
        public virtual void FixedUpdateState()
        {

        }
    }


    public abstract class PlayerState : State
    {
        public override void Initialize(StateData data)
        {
            // Ensure it's the correct type and cast it
            var playerData = data as PlayerStateData;
            if (playerData != null)
            {
                InitializePlayerState(playerData);
            }
        }

    }

    public abstract class GameState : State
    {
        public override void Initialize(StateData data)
        {
            // Ensure it's the correct type and cast it
            var gameData = data as GameStateData;
            if (gameData != null)
            {
                InitializeGameState(gameData);
            }
        }

    }
}
