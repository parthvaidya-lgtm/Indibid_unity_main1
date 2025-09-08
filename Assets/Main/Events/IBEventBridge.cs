using System;
using Indibid.Main.Constants;
using IndibidSdk.Runtime.Events;
using IndibidSdk.Runtime.Utilities;
using UnityEngine;

namespace Indibid.Main.Events
{
    public class IBEventBridge : IBStaticObjectSingleton<IBEventBridge>
    {
        private void OnEnable()
        {
            IBSdkEvents.RegisterEvent<IBGameStartInfo>(IBEvents.k_OnGameStarted, OnGameStarted);
            IBSdkEvents.RegisterEvent<IBGameSessionQuitInfo>(IBEvents.k_OnQuitButtonPressed, OnPlayerQuitIntent);
        }

        private void OnDisable()
        {
            IBSdkEvents.UnregisterEvent<IBGameStartInfo>(IBEvents.k_OnGameStarted, OnGameStarted);
            IBSdkEvents.UnregisterEvent<IBGameSessionQuitInfo>(IBEvents.k_OnQuitButtonPressed, OnPlayerQuitIntent);
        }

        private void OnGameStarted(IBGameStartInfo info)
        {
            IBEventHandler.ExecuteEvent(IBMainEvents.k_OnGameStarted, info);
        }
        
        private void OnPlayerQuitIntent(IBGameSessionQuitInfo info)
        {
            IBEventHandler.ExecuteEvent(IBMainEvents.k_OnSubmitScore, info);
        }
    }
}