using UnityEngine;
using Cinemachine;
using System.Collections.Generic;
using com.indibid.runner.Events;

namespace indibid.runner.core
{
    public class GameCameraManager : MonoBehaviour
    {
        public enum ViewType
        {
            CharacterSelection,
            GameStart,
            GameOver
        }

        public CinemachineVirtualCamera characterSelectionView; // Camera for character selection view
        public CinemachineVirtualCamera gameStartView;          // Camera for game start view
        public CinemachineVirtualCamera gameOverView;           // Camera for game over view

        public float defaultBlendDuration = 1.5f;               // Default duration for blending between cameras

        private ViewType currentView;                           // To store the currently active view
        private CinemachineBrain cinemachineBrain;              // Reference to the CinemachineBrain

        // Dictionary to define specific blends for transitions
        private Dictionary<(ViewType, ViewType), CinemachineBlendDefinition> customBlends;

        private void Start()
        {
            // Initialize the CinemachineBrain on the main camera
            cinemachineBrain = Camera.main.GetComponent<CinemachineBrain>();

            // Set the default active view to GameStart
            currentView = ViewType.GameStart;
            ActivateView(currentView);

            // Initialize custom blends
            InitializeCustomBlends();

            // Subscribe to events
            GSEventHandler.RegisterEvent(GameEvents.k_OnCharacterSelectionView, SwitchToCharacterSelectionView);
            GSEventHandler.RegisterEvent(GameEvents.k_OnGameStartView, SwitchToGameStartView);
            GSEventHandler.RegisterEvent(GameEvents.k_OnGameOverView, SwitchToGameOverView);
        }

        private void OnDisable()
        {
            // Unsubscribe from events
            GSEventHandler.UnregisterEvent(GameEvents.k_OnCharacterSelectionView, SwitchToCharacterSelectionView);
            GSEventHandler.UnregisterEvent(GameEvents.k_OnGameStartView, SwitchToGameStartView);
            GSEventHandler.UnregisterEvent(GameEvents.k_OnGameOverView, SwitchToGameOverView);
        }

        private void InitializeCustomBlends()
        {
            customBlends = new Dictionary<(ViewType, ViewType), CinemachineBlendDefinition>
            {
                { ( ViewType.GameStart,ViewType.CharacterSelection), new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.Cut, 0f) },
                { (ViewType.CharacterSelection, ViewType.GameStart), new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.EaseInOut, 1.5f) },
                { (ViewType.GameStart, ViewType.GameOver), new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.Cut, 0f) },
                { (ViewType.GameOver, ViewType.CharacterSelection), new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.EaseIn, 2f) }
            };
        }

        public void SwitchToView(ViewType viewType)
        {
            // If the requested view is already active, do nothing
            if (currentView == viewType)
            {
                Debug.Log("View already active: " + viewType);
                return;
            }

            // Determine blend for the transition
            if (customBlends.TryGetValue((currentView, viewType), out var blendDefinition))
            {
                cinemachineBrain.m_DefaultBlend = blendDefinition;
            }
            else
            {
                // Fallback to default blend
                cinemachineBrain.m_DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.EaseInOut, defaultBlendDuration);
            }

            // Set the new view and update the priority accordingly
            currentView = viewType;
            ActivateView(viewType);
        }

        private void ActivateView(ViewType viewType)
        {
            // Set all views to low priority initially
            characterSelectionView.Priority = 0;
            gameStartView.Priority = 0;
            gameOverView.Priority = 0;

            // Activate the corresponding camera based on the view type
            switch (viewType)
            {
                case ViewType.CharacterSelection:
                    characterSelectionView.Priority = 10;
                    break;
                case ViewType.GameStart:
                    gameStartView.Priority = 10;
                    break;
                case ViewType.GameOver:
                    gameOverView.Priority = 10;
                    break;
            }
        }

        // Event Handlers
        private void SwitchToCharacterSelectionView()
        {
            SwitchToView(ViewType.CharacterSelection);
        }

        private void SwitchToGameStartView()
        {
            SwitchToView(ViewType.GameStart);
        }

        private void SwitchToGameOverView()
        {
            SwitchToView(ViewType.GameOver);
        }

        // Example to trigger a view change (replace with actual game events)
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                SwitchToView(ViewType.CharacterSelection);
            }

            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                SwitchToView(ViewType.GameStart);
            }

            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                SwitchToView(ViewType.GameOver);
            }
        }
    }
}
