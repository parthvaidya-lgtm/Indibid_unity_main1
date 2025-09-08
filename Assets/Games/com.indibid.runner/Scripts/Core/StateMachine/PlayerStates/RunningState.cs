using System;
using System.Collections.Generic;
using com.indibid.runner.Events;
using UnityEngine;
using UnityEngine.Rendering.Universal; // Ensure this is included

namespace com.indibid.runner.Core
{
    [Serializable]
    public struct Command
    {
        public SwipeDirection SwipeDirection;
        public int CurrentLane;
        public int PreviousLane;

        public Command(SwipeDirection swipeDirection, int currLane, int previousLane)
        {
            SwipeDirection = swipeDirection;
            CurrentLane = currLane;
            PreviousLane = previousLane;
        }
    }

    public class RunningState : PlayerState
    {
        private Progress m_StateProgress = Progress.Inactive;
        bool startedRunning = false;
        private Vector3 startPosition;
        private float distanceTraveled;

        private bool isChangingLaneLeft;
        private bool isChangingLaneRight;

        [Header("Renderer Data")]
        public UniversalRendererData universalRendererData;
        public string featureName = "FullScreenPassRendererFeature";
        private Material passMaterial;

        [Header("Speed Line Properties")]
        public float minSpeed = 20f; // Minimum speed for the effect to start
        // public float maxSpeed = 50f; // Maximum speed for the effect to max out
        public float defaultLineCount = 0f;
        public float defaultLineSpeed = 0f;
        public float maxLineCount = 50f;
        public float maxLineSpeed = 20f;

        private FullScreenPassRendererFeature fullScreenPassFeature;

        private List<Command> m_ListOfCommands = new List<Command>(4);

        PlayerStateData m_PlayerData;

        protected override void InitializePlayerState(PlayerStateData playerData)
        {
            base.InitializePlayerState(playerData);
            m_PlayerData = playerData;

            GSEventHandler.RegisterEvent(GameEvents.k_OnPlayerExitIdle, OnPlayerStartRunning);
            GSEventHandler.RegisterEvent(GameEvents.k_OnPlayerDied, OnPlayerStoppedRunning);

            SetupSpeedLineFeature();
        }

        private void SetupSpeedLineFeature()
        {
            if (universalRendererData == null)
            {
                Debug.LogError("UniversalRendererData is not assigned.");
                return;
            }

            foreach (var feature in universalRendererData.rendererFeatures)
            {
                if (feature is FullScreenPassRendererFeature fullScreenPass &&
                    feature.name == featureName)
                {
                    fullScreenPassFeature = fullScreenPass;
                    passMaterial = fullScreenPass.passMaterial;

                    if (passMaterial != null)
                    {
                        defaultLineCount = passMaterial.GetFloat("_Line_Count");
                        defaultLineSpeed = passMaterial.GetFloat("_Line_Speed");
                    }

                    DisableFullScreenPassFeature(); // Disable initially
                    return;
                }
            }

            Debug.LogError($"Renderer feature '{featureName}' not found in UniversalRendererData.");
        }

        private void UpdateSpeedLineEffect()
        {
            if (passMaterial == null || fullScreenPassFeature == null) return;

            float currentSpeed = Mathf.Clamp(m_PlayerData.m_LaneRunner.followSpeed, minSpeed, GameManager.s_Instance.GetCurrentDifficultySettings().m_MaxSpeed);
            float speedFactor = (currentSpeed - minSpeed) / (GameManager.s_Instance.GetCurrentDifficultySettings().m_MaxSpeed - minSpeed);

            if (currentSpeed > minSpeed)
            {
                EnableFullScreenPassFeature();
                passMaterial.SetFloat("_Line_Count", Mathf.Lerp(defaultLineCount, maxLineCount, speedFactor));
                passMaterial.SetFloat("_Line_Speed", Mathf.Lerp(defaultLineSpeed, maxLineSpeed, speedFactor));
            }
            else
            {
                DisableFullScreenPassFeature();
                ResetSpeedLineProperties();
            }
        }

        private void ResetSpeedLineProperties()
        {
            if (passMaterial != null)
            {
                passMaterial.SetFloat("_Line_Count", defaultLineCount);
                passMaterial.SetFloat("_Line_Speed", defaultLineSpeed);
            }
        }

        private void EnableFullScreenPassFeature()
        {
            if (fullScreenPassFeature != null)
            {
                fullScreenPassFeature.SetActive(true);
            }
        }

        private void DisableFullScreenPassFeature()
        {
            if (fullScreenPassFeature != null)
            {
                fullScreenPassFeature.SetActive(false);
            }
        }

        private void GetInput(SwipeDirection direction)
        {
            int prvLane = m_PlayerData.m_LaneRunner.lane;
            int currLane = prvLane;

            switch (direction)
            {
                case SwipeDirection.Left:
                    if (m_PlayerData.m_LaneRunner.lane > 1)
                    {
                        SwitchLanes(direction);
                        isChangingLaneLeft = true;
                        isChangingLaneRight = false;
                        m_PlayerData.m_LaneRunner.lane--;
                    }
                    break;

                case SwipeDirection.Right:
                    if (m_PlayerData.m_LaneRunner.lane < 3)
                    {
                        SwitchLanes(direction);
                        isChangingLaneRight = true;
                        isChangingLaneLeft = false;
                        m_PlayerData.m_LaneRunner.lane++;
                    }
                    break;

                default:
                    isChangingLaneLeft = false;
                    isChangingLaneRight = false;
                    break;
            }

            currLane = m_PlayerData.m_LaneRunner.lane;
            m_ListOfCommands.Add(new Command(direction, currLane, prvLane));
        }

        private bool IsChangingLaneLeft() => isChangingLaneLeft;
        private bool IsChangingLaneRight() => isChangingLaneRight;

        private void SwitchLanes(SwipeDirection direction)
        {
            m_PlayerData.m_PlayerAnimator.SetInteger("AbilityIntValue", (int)direction);
        }

        private void OnPlayerStoppedRunning()
        {
            startedRunning = false;
            InputSystem.GetInput -= GetInput;
            DisableFullScreenPassFeature();
            ResetSpeedLineProperties();
        }

        private void OnPlayerStartRunning()
        {
            GSEventHandler.ExecuteEvent(GameEvents.k_OnGameStart);
            InputSystem.GetInput += GetInput;
            startedRunning = true;
        }

        public override bool CanStart() => m_StateProgress != Progress.Active && startedRunning;

        public override void Started()
        {
            m_StateProgress = Progress.Active;
            m_PlayerData.m_Collider.enabled = true;
        }

        public override bool CanStop() => m_StateProgress == Progress.Active && !startedRunning;

        public override void Stopped()
        {
            m_ListOfCommands.Clear();
            m_StateProgress = Progress.Completed;
            startedRunning = false;
        }


        public override void UpdateState()
        {
            if (!startedRunning) return;

            if (Input.GetKeyDown(KeyCode.C))
            {
                CancelLaneChange();
            }

            SwitchingLanes();

            float newDistanceTraveled = transform.position.z - startPosition.z;
            // if (Math.Abs(newDistanceTraveled - distanceTraveled) > Mathf.Epsilon)
            {
                distanceTraveled = newDistanceTraveled;
                GSEventHandler.ExecuteEvent(GameEvents.k_OnDistanceTravelled, distanceTraveled);
            }
            startPosition = transform.position;

            // Update speed line effect
            UpdateSpeedLineEffect();
        }

        public void CancelLaneChange()
        {
            if (m_PlayerData.m_PlayerAnimator.GetBool("Switch"))
            {
                if (m_ListOfCommands.Count > 0)
                {
                    Command lastCommand = m_ListOfCommands[m_ListOfCommands.Count - 1];
                    m_PlayerData.m_LaneRunner.lane = lastCommand.PreviousLane;
                    m_ListOfCommands.RemoveAt(m_ListOfCommands.Count - 1);
                }
            }
        }

        private void SwitchingLanes()
        {
            float laneBlend = m_PlayerData.m_LaneRunner.laneBlend;

            if (laneBlend == 1)
            {
                m_PlayerData.m_PlayerAnimator.SetBool("Switch", false);
                m_PlayerData.m_PlayerAnimator.SetFloat("HorizontalRunSpeed", 0);
                m_PlayerData.m_PlayerAnimator.SetFloat("HorizontalJumpSpeed", 0);
                m_PlayerData.m_PlayerAnimator.SetFloat("HorizontalSlideSpeed", 0);
            }
            else if (!m_PlayerData.m_PlayerAnimator.GetBool("Switch"))
            {
                m_PlayerData.m_PlayerAnimator.SetBool("Switch", true);
            }

            if (!m_PlayerData.m_StateManager.IsStateActive<SlideState>() && !m_PlayerData.m_StateManager.IsStateActive<JumpState>())
            {
                UpdateLaneChange(laneBlend, "HorizontalRunSpeed");
            }
        }

        private void UpdateLaneChange(float laneBlend, string parameterName)
        {
            if (laneBlend > 0 && laneBlend < 1)
            {
                m_PlayerData.m_PlayerAnimator.SetFloat(parameterName,
                    Mathf.Lerp(0, IsChangingLaneLeft() ? -1 : 1, laneBlend));
            }
            else if (laneBlend == 1)
            {
                m_PlayerData.m_PlayerAnimator.SetFloat(parameterName, 0);
            }
        }

        public override void InActiveUpdate()
        {
        }

        private void OnDisable()
        {
            DisableFullScreenPassFeature();
            ResetSpeedLineProperties();
        }
    }
}
