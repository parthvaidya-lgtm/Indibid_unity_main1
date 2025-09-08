using System;
using com.indibid.runner.Events;
using UnityEngine;
using static com.indibid.runner.Types;
using System.Collections;
using IndibidSdk.Runtime.Events;
using IndibidSdk.Runtime.Utilities;

namespace com.indibid.runner.Core
{
    public enum FallStateType
    {
        TripFall = 0,
        FallDown = 1,
        Tired = 2
    }

    public class FallState : PlayerState
    {
        private Progress StateProgress;
        public float reductionDuration = 1.5f;  // Time to reduce speed to 0
        private float groundY = 0f;  // Define the Y-level that represents the ground
        private float fallSpeed = 15f;  // Speed at which the player falls
        private float verticalVelocity = 0f;  // Tracks the downward velocity
        private int m_AbilityIntValue = 0;
        private PlayerStateData m_PlayerData;
        private FallStateType fallStateType = FallStateType.TripFall;
        protected override void InitializePlayerState(PlayerStateData playerData)
        {
            base.InitializePlayerState(playerData);
            m_PlayerData = playerData;
            GSEventHandler.RegisterEvent<ObstacleData>(GameEvents.k_OnPlayerHit, OnPlayerHit);
            GSEventHandler.RegisterEvent(GameEvents.k_OnGameTimerFinished, OnGameTimeFinished);
        }

        private void OnPlayerHit(ObstacleData data)
        {
            if (m_PlayerData.m_StateManager.IsStateActive<InvincibilityState>()) // this will cause issues with time related stuff !
            {
                return;
            }
            fallStateType = FallStateType.FallDown;
            StateProgress = Progress.Active;
            if (data.type == ObstacleType.ManholeBarriers)
            {
                m_AbilityIntValue = (int)FallStateType.FallDown;
                m_PlayerData.m_PlayerAnimator.SetInteger("AbilityIntValue", m_AbilityIntValue);
                return;
            }
            m_AbilityIntValue = (int)FallStateType.TripFall;
            m_PlayerData.m_PlayerAnimator.SetInteger("AbilityIntValue", m_AbilityIntValue);


            if ((FallStateType)m_AbilityIntValue == FallStateType.TripFall)
            {
                // Start the fall coroutine to simulate falling to the ground
                StartCoroutine(SimulateFallToGround());
            }
        }
        private void OnGameTimeFinished()
        {
            StartCoroutine(SmoothReduceToZero(m_PlayerData.m_LaneRunner.followSpeed, reductionDuration));
        }

        public override bool CanStart()
        {
            if (m_PlayerData.isImmortal) return false;
            return StateProgress == Progress.Active;
        }

        public override void Started()
        {
            Debug.Log("<color=Lime> Fall State</color>");
            StateProgress = Progress.Completed;
            m_PlayerData.m_PlayerAnimator.SetTrigger("Fall"); // Trigger the Fall animation
            m_PlayerData.m_LaneRunner.follow = false;
            GetComponent<CapsuleCollider>().enabled = false;
            GSEventHandler.ExecuteEvent(GameEvents.k_OnPlayerDied);
            GSEventHandler.ExecuteEvent(GameEvents.k_OnGameTimerStop);
            GSEventHandler.ExecuteEvent(GameEvents.k_OnGamePause);


            

            // Start the coroutine to execute actions after the animation
            StartCoroutine(ExecuteAfterAnimationDelay());
        }

        // Coroutine to wait for the animation to finish and add additional delay
        private IEnumerator ExecuteAfterAnimationDelay()
        {
            

            // Add additional delay after the animation
            yield return new WaitForSeconds(2f); // Adjust the delay as needed
            // Execute delayed actions
            UIManager.s_Instance.OpenViewController(UIConstants.TimeUpScoreViewController);
            GSEventHandler.ExecuteEvent<FallStateType>(GameEvents.k_OnGameEnd, fallStateType);



            // Now safely submit score //parth
            StartCoroutine(SubmitScoreAfterUILoad());


            ////added this information here parth


            //IBGameSessionQuitInfo iBGameSessionQuitInfo = new IBGameSessionQuitInfo();
            //iBGameSessionQuitInfo.Score = ScoreManager.CalculateScore();
            //IBSdkEvents.ExecuteEvent<IBGameSessionQuitInfo>(IBEvents.k_OnQuitButtonPressed, iBGameSessionQuitInfo);
        }


        // Coroutine to safely submit score after UI is loaded by parth
        private IEnumerator SubmitScoreAfterUILoad()
        {
            // Wait until the TimeUpScoreViewController exists
            ViewController scoreVC = null;
            while ((scoreVC = UIManager.s_Instance.GetViewController(UIConstants.TimeUpScoreViewController)) == null)
            {
                yield return null; // wait one frame
            }

            // Open the UI if not already open
            scoreVC.Open();

            // Small buffer to ensure UI finishes opening (optional, 1 frame may be enough)
            yield return null;

            // Now submit the score safely
            IBGameSessionQuitInfo quitInfo = new IBGameSessionQuitInfo
            {
                Score = ScoreManager.CalculateScore()
            };

            IBSdkEvents.ExecuteEvent<IBGameSessionQuitInfo>(IBEvents.k_OnQuitButtonPressed, quitInfo);
            IBDebug.LogCtx("Score submitted safely after UI loaded", this);



        }




        private IEnumerator SimulateFallToGround()
        {
            Vector3 position = transform.position;
            while (position.y > groundY)
            {
                // Apply gravity effect to make the player fall
                verticalVelocity += fallSpeed * Time.deltaTime;
                position.y -= verticalVelocity * Time.deltaTime;

                // Clamp position to ground level if needed
                if (position.y <= groundY)
                {
                    position.y = groundY;
                }

                // Update the player's position
                transform.position = position;
                yield return null;
            }

            // Ensure player lands at ground level
            position.y = groundY;
            transform.position = position;
            verticalVelocity = 0f;
            Debug.Log("Player has landed on the ground.");
        }

        private IEnumerator SmoothReduceToZero(float value, float duration)
        {
            float elapsedTime = 0f;
            float initialValue = value;
            yield return new WaitUntil(() => !m_PlayerData.m_StateManager.IsStateActive<JumpState>());
            yield return new WaitForEndOfFrame();

            fallStateType = FallStateType.Tired;
            m_AbilityIntValue = (int)FallStateType.Tired;
            StateProgress = Progress.Active;
            m_PlayerData.m_PlayerAnimator.SetInteger("AbilityIntValue", m_AbilityIntValue);
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                value = Mathf.Lerp(initialValue, 0, elapsedTime / duration);
                m_PlayerData.m_LaneRunner.followSpeed = value;
                Debug.Log($"Value: {value}");
                yield return null;
            }

            value = 0;
            Debug.Log("Final Value: 0");
        }

        public override void UpdateState() { }

        public override bool CanStop()
        {
            return true;
        }

        public override void Stopped()
        {
            StateProgress = Progress.Completed;
        }

        public override void InActiveUpdate() { }
    }
}
