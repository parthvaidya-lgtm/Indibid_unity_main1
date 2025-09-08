using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using IndibidSdk.Runtime.Events;
using IndibidSdk.Runtime.Utilities;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IndibidSdk.Runtime.Core
{
    public interface IBSdkModule { }
    
    [DefaultExecutionOrder(-9998)]
    public class IBSdk : IBStaticObjectSingleton<IBSdk>, IAssetBundleOwner
    {
        private readonly Dictionary<Type, IBSdkModule> s_Managers = new Dictionary<Type, IBSdkModule>();

        private static IGameDataManager s_GameData;
        public static IGameDataManager GameData => s_GameData ??= GetManager<IGameDataManager>();

        protected override void OnAwake()
        {
            base.OnAwake();
            IBDebug.SetLogFlags((LogLevel)7);
        }

        private void OnEnable()
        {
            IBSdkEvents.RegisterEvent<IBGameStartInfo>(IBEvents.k_OnGameStarted, OnGameStarted);
            IBSdkEvents.RegisterEvent<IBGameSessionStartInfo>(IBEvents.k_OnGameSessionStarted, OnGameSessionStarted);
            IBSdkEvents.RegisterEvent<IBGameEndedInfo>(IBEvents.k_OnGameSessionEnded, OnGameSessionEnded);
            IBSdkEvents.RegisterEvent<IBGameSessionQuitInfo>(IBEvents.k_OnQuitButtonPressed, OnPlayerQuitIntent);
            IBSdkEvents.RegisterEvent<IBGameSessionReplayInfo>(IBEvents.k_OnReplayButtonPressed, OnPlayerReplayIntent);
        }

        private void OnDisable()
        {
            IBSdkEvents.UnregisterEvent<IBGameStartInfo>(IBEvents.k_OnGameStarted, OnGameStarted);
            IBSdkEvents.UnregisterEvent<IBGameSessionStartInfo>(IBEvents.k_OnGameSessionStarted, OnGameSessionStarted);
            IBSdkEvents.UnregisterEvent<IBGameEndedInfo>(IBEvents.k_OnGameSessionEnded, OnGameSessionEnded);
            IBSdkEvents.UnregisterEvent<IBGameSessionQuitInfo>(IBEvents.k_OnQuitButtonPressed, OnPlayerQuitIntent);
            IBSdkEvents.UnregisterEvent<IBGameSessionReplayInfo>(IBEvents.k_OnReplayButtonPressed, OnPlayerReplayIntent);
        }

        public static void RegisterManager<T>(T manager) where T : class, IBSdkModule
        {
            Instance.s_Managers.Add(typeof(T), manager);
            IBDebug.Log($"Manager {typeof(T).Name} registered");
        }
        
        public static T GetManager<T>() where T : class, IBSdkModule
        {
            if (Instance.s_Managers.TryGetValue(typeof(T), out var manager))
            {
                return manager as T;
            }

            return null;
        }

        private void OnGameStarted(IBGameStartInfo data)
        {
            IBDebug.LogCtx("On game started first time", this);
        }

        private void OnGameSessionStarted(IBGameSessionStartInfo data)
        {
            IBDebug.LogCtx("On game session started", this);
        }

        private void OnGameSessionEnded(IBGameEndedInfo data)
        {
            IBDebug.LogCtx("On game session ended", this);
        }

        private void OnPlayerQuitIntent(IBGameSessionQuitInfo data)
        {
            IBDebug.LogCtx("On quit button pressed", this);
        }

        private void OnPlayerReplayIntent(IBGameSessionReplayInfo data)
        {
            IBDebug.LogCtx("On replay button pressed", this);
        }
    }
}