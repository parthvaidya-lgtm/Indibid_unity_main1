using System;
using System.Collections;
using System.Collections.Generic;
using Dreamteck.Forever;
using com.indibid.runner.Events;
using UnityEngine;
namespace com.indibid.runner.Core
{

    public class IdleState : PlayerState
    {
        [SerializeField] private float m_IdleTime = 3;
        Progress m_StateProgress = Progress.Inactive;

        float m_TimeSinceStarted = 0;
        private bool isActive = false;
        private float m_InitialSpeed = 20f;
        // Flag to track whether the counter has finished
        private bool m_CounterFinished = false;
        PlayerStateData m_PlayerData;

        protected override void InitializePlayerState(PlayerStateData playerData)
        {
            base.InitializePlayerState(playerData);
            m_PlayerData = playerData;
            GSEventHandler.RegisterEvent<LaneRunner>(GameEvents.k_OnCharacterReady, OnCharacterReady);
            GSEventHandler.RegisterEvent(GameEvents.k_OnCountDownFinished, OnCounterFinished);
            m_InitialSpeed = m_PlayerData.m_LaneRunner.followSpeed;

        }
        // public override void Initialize(PlayerStateData data)
        // {
        //     base.Initialize(data);
        //     // LevelGenerator.onReady += PlayerReady;
        //     GSEventHandler.RegisterEvent<LaneRunner>(GameEvents.k_OnCharacterReady, OnCharacterReady);
        //     GSEventHandler.RegisterEvent(GameEvents.k_OnCounterFinished, OnCounterFinished);
        //     m_InitialSpeed = m_LaneRunner.followSpeed;
        // }

        private void OnCharacterReady(LaneRunner runner)
        {
            PlayerReady();
        }

        private void PlayerReady()
        {
            m_StateProgress = Progress.Inactive;
            m_PlayerData.m_LaneRunner.follow = true;
            isActive = true;
            m_PlayerData.m_LaneRunner.followSpeed = 0;
            m_PlayerData.m_PlayerAnimator.Rebind();

        }

        // The counter finished callback
        private void OnCounterFinished()
        {
            // Set the flag to true when the counter finishes
            m_CounterFinished = true;
        }
        public override bool CanStart()
        {
            return m_StateProgress == Progress.Inactive && isActive;
        }
        public override bool CanStop()
        {
            return m_CounterFinished;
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
            m_PlayerData.m_PlayerAnimator.SetTrigger("Run");
            m_CounterFinished = false;
            m_TimeSinceStarted = 0;
            // GetComponent<BoxCollider>().enabled = true;
            m_StateProgress = Progress.Completed;
            m_PlayerData.m_LaneRunner.followSpeed = m_InitialSpeed;
            GSEventHandler.ExecuteEvent(GameEvents.k_OnPlayerStartedRunning);
            GSEventHandler.ExecuteEvent(GameEvents.k_OnPlayerExitIdle);
        }
        public override void UpdateState()
        {
            m_TimeSinceStarted += Time.deltaTime;
        }
    }
}
