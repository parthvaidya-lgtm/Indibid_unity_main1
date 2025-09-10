using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using com.indibid.quizup;
using com.indibid.runner.activity;
using Indibid.Main.Constants;
using Indibid.Main.Data;
using Indibid.Main.Events;
using IndibidSdk.Runtime.Core;
using IndibidSdk.Runtime.Events;
using IndibidSdk.Runtime.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Indibid.Main
{
    public interface IIndibidUnityModule { }
    [DefaultExecutionOrder(-9999)]
    public class IBUnity : IBStaticObjectSingleton<IBUnity>, IAssetBundleOwner
    {
        private readonly Dictionary<Type, IIndibidUnityModule> m_Managers = new Dictionary<Type, IIndibidUnityModule>();
        private static IFlutterUnityMessageManager s_Messenger;
        public static IFlutterUnityMessageManager Messenger => s_Messenger ??= GetManager<IFlutterUnityMessageManager>();
        private IAssetBundleLoader m_AssetBundleLoader;

        private string _lastSentRunnerLogJson;
        private IAssetBundleLoader AssetBundleLoader => m_AssetBundleLoader ??= new IBAssetBundleLoader(this);
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            GetInstance("Indibid_Main_Managers");
            IBDebug.LogCtx("Indibid Unity Main Initializing...", Instance);
            Instance.InitializeFlutterUnityMessenger();
            Instance.InitializeBundleLoader();
            Instance.gameObject.AddComponent<IBSdk>();
            Instance.gameObject.AddComponent<IBEventBridge>();
            Instance.gameObject.AddComponent<IBGameDataManager>();
        }
        private void InitializeFlutterUnityMessenger() => IBFlutterUnityMessageManager.Initialize();
        private void InitializeBundleLoader()
        {
            AssetBundleLoader.OnStartLoading += OnBundleLoadStart;
            AssetBundleLoader.OnProgress += OnBundleLoadProgress;
            AssetBundleLoader.OnComplete += OnBundleLoadComplete;
            AssetBundleLoader.OnError += OnBundleLoadError;
        }
        private void OnBundleLoadStart()
        {
            IBDebug.Log($"{GetType().Name}: Bundle load started...");
        }
        private void OnBundleLoadProgress(float progress)
        {
            IBDebug.Log($"{GetType().Name}: Bundle load progress -- {progress}");
            IBEventHandler.ExecuteEvent(IBMainEvents.k_OnBundleLoadProgress, progress);
        }
        //private void OnBundleLoadComplete(AssetBundle bundle)
        //{
        //    IBDebug.Log($"{GetType().Name}: Bundle load complete. Loading game...");
        //    IBEventHandler.ExecuteEvent(IBMainEvents.k_OnBundleLoadComplete);
        //    var scenePaths = bundle.GetAllScenePaths();
        //    var path = scenePaths.FirstOrDefault(s => s.Contains(IBSceneNames.GAME_SCENE));
        //    SceneManager.LoadSceneAsync(Path.GetFileNameWithoutExtension(path));
        //}

        private void OnBundleLoadComplete(AssetBundle bundle)
        {
            IBDebug.Log($"{GetType().Name}: Bundle load complete. Loading game...");
            IBEventHandler.ExecuteEvent(IBMainEvents.k_OnBundleLoadComplete);

            var scenePaths = bundle.GetAllScenePaths();

            if (scenePaths == null || scenePaths.Length == 0)
            {
                OnBundleLoadError("AssetBundle contains no scenes.");
                return;
            }

            foreach (var p in scenePaths)
                IBDebug.Log($"{GetType().Name}: Scene in bundle -> {p}");

            // Force HomeScreen if present
            string chosenPath = scenePaths
                .FirstOrDefault(s => s.IndexOf("HomeScreen", StringComparison.OrdinalIgnoreCase) >= 0);

            // If not found, fallback to IBSceneNames.GAME_SCENE
            if (string.IsNullOrEmpty(chosenPath))
                chosenPath = scenePaths
                    .FirstOrDefault(s => s.IndexOf(IBSceneNames.GAME_SCENE, StringComparison.OrdinalIgnoreCase) >= 0);

            // If still not found, fallback to the first scene
            if (string.IsNullOrEmpty(chosenPath))
                chosenPath = scenePaths[0];

            string sceneName = Path.GetFileNameWithoutExtension(chosenPath);
            IBDebug.Log($"{GetType().Name}: Loading scene '{sceneName}' from '{chosenPath}'.");
            SceneManager.LoadSceneAsync(sceneName);
        }
        private void OnBundleLoadError(string error)
        {
            IBDebug.LogError($"{GetType().Name}: Error loading asset bundle -- {error}");
        }
        public static void RegisterManager<T>(T manager) where T : class, IIndibidUnityModule
        {
            Instance.m_Managers.Add(typeof(T), manager);
            IBDebug.Log($"Manager {typeof(T).Name} registered");
        }
        public static T GetManager<T>() where T : class, IIndibidUnityModule
        {
            if (Instance.m_Managers.TryGetValue(typeof(T), out var manager))
            {
                return manager as T;
            }
            return null;
        }
        public void LoadGame(string bundleName)
        {
            if (!Application.isPlaying)
                return;
            string subDir;
#if UNITY_IOS
    subDir = "iOS";
#elif UNITY_ANDROID
    subDir = "Android";
#else
            subDir = "Android"; // fallback for Editor/other platforms
#endif
            // TODO: When remote loading is implemented remove path construction and simply use path/bundle name as is
            string bundleNameFull = $"indibid_{bundleName.ToLower()}_{subDir.ToLower()}.bundle";
            var path = Path.Combine(Application.streamingAssetsPath, subDir, bundleNameFull);
            AssetBundleLoader.LoadAssetBundle(path, false);
        }
        private void Start()
        {
            IBDebug.LogCtx("Indibid Unity Main Initialized", this);
            NotifyFlutterGameInit();
        }
        private void NotifyFlutterGameInit()
        {
            Messenger.SendFlutterMessage(new UFMessageRequest()
            {
                id = (int)U2FMessageIds.GameManagerInit,
                data = null
            });
        }
        private void OnEnable()
        {
            IBEventHandler.RegisterEvent<UFMessageResponse>(IBMainEvents.k_OnFlutterMessageReceived, OnFlutterMessageReceivedEvent);
            IBEventHandler.RegisterEvent<UFMessageRequest>(IBMainEvents.k_OnFlutterMessageSent, OnFlutterMessageSentEvent);
            IBEventHandler.RegisterEvent<IBGameStartInfo>(IBMainEvents.k_OnGameStarted, OnGameStartedEvent);
            IBEventHandler.RegisterEvent<IBGameSessionQuitInfo>(IBMainEvents.k_OnSubmitScore, OnScoreSubmissionEvent);
        }
        private void OnDisable()
        {
            IBDebug.LogCtx("Unloading asset bundles", this);
            AssetBundleLoader.ReleaseAllBundles();
            IBEventHandler.UnregisterEvent<UFMessageResponse>(IBMainEvents.k_OnFlutterMessageReceived, OnFlutterMessageReceivedEvent);
            IBEventHandler.UnregisterEvent<UFMessageRequest>(IBMainEvents.k_OnFlutterMessageSent, OnFlutterMessageSentEvent);
            IBEventHandler.UnregisterEvent<IBGameStartInfo>(IBMainEvents.k_OnGameStarted, OnGameStartedEvent);
            IBEventHandler.UnregisterEvent<IBGameSessionQuitInfo>(IBMainEvents.k_OnSubmitScore, OnScoreSubmissionEvent);
        }
        //old logic
        //private void OnFlutterMessageReceivedEvent(UFMessageResponse message)
        //{
        //    switch ((F2UMessageIds)message.id)
        //    {
        //        case F2UMessageIds.SetData:
        //            OnSetDataMessage((message.data as JObject)!.ToObject<UFGameSessionData>());
        //            break;
        //    }
        //}

        private void OnFlutterMessageReceivedEvent(UFMessageResponse message)
        {
            switch ((F2UMessageIds)message.id)
            {
                case F2UMessageIds.SetData:
                    {
                        var jObj = message.data as Newtonsoft.Json.Linq.JObject;
                        var uf = jObj!.ToObject<UFGameSessionData>();

                        //  store for the quiz scene to read
                        if (!string.IsNullOrEmpty(uf.questionBankJson))
                            QuizDataBus.OverrideQuestionBankJson = uf.questionBankJson;

                        OnSetDataMessage(uf);
                        break;
                    }
            }
        }
        private void OnSetDataMessage(UFGameSessionData data)
        {
            var userInfo = new IBUserInfo { UserId = data.userData.user_id, Username = data.userData.username, AvatarUrl = data.userData.avatarUrl };
            var gameData = new IBGameInfo
            {
                User = userInfo,
                Difficulty = data.difficulty,
                Mode = data.mode
            };
            IBSdk.GameData.SetData(gameData);
            LoadGame(data.assetBundlePath);
        }
        private void OnFlutterMessageSentEvent(UFMessageRequest data)
        {
        }
        private void OnGameStartedEvent(IBGameStartInfo info)
        {
            IBDebug.LogCtx($"Player started game.", this);
            Messenger.SendFlutterMessage(new UFMessageRequest()
            {
                id = (int)U2FMessageIds.GameStarted,
                data = null
            });
        }
        //sending score for runner and quiz solution
        //private void OnScoreSubmissionEvent(IBGameSessionQuitInfo info)
        //{
        //    IBDebug.LogCtx($"Player ended game session. Submitting final score -- {info.Score}", this);


        //    var user = IBSdk.GameData.GameInfo.User;
        //    Messenger.SendFlutterMessage(new UFMessageRequest()
        //    {
        //        id = (int)U2FMessageIds.SubmitScore,
        //        data = new UFGameScoreData()
        //        {
        //            score = info.Score,
        //            userData = new UFUserData
        //            {
        //                user_id = user.UserId,
        //                username = user.Username,
        //                avatarUrl = user.AvatarUrl
        //            },
        //            metadata = SendRunnerLogData()
        //        },
        //    });

        //}

        private void OnScoreSubmissionEvent(IBGameSessionQuitInfo info)
        {
            IBDebug.LogCtx($"Player ended game session. Submitting final score -- {info.Score}", this);

            var user = IBSdk.GameData.GameInfo.User;

            string runnerLog = null;
            string quizLog = null;

            // Safely try runner log
            try
            {
                runnerLog = SendRunnerLogData();
            }
            catch (System.Exception e)
            {
                IBDebug.LogError($"[ScoreSubmission] Runner log failed: {e}");
            }

            // Safely try quiz log
            try
            {
                quizLog = SendQuizLogData();
            }
            catch (System.Exception e)
            {
                IBDebug.LogError($"[ScoreSubmission] Quiz log failed: {e}");
            }

            // Combine both into metadata
            var metadata = new JObject();
            if (!string.IsNullOrEmpty(runnerLog)) metadata["runnerLog"] = runnerLog;
            if (!string.IsNullOrEmpty(quizLog)) metadata["quizLog"] = quizLog;

            Messenger.SendFlutterMessage(new UFMessageRequest()
            {
                id = (int)U2FMessageIds.SubmitScore,
                data = new UFGameScoreData()
                {
                    score = info.Score,
                    userData = new UFUserData
                    {
                        user_id = user.UserId,
                        username = user.Username,
                        avatarUrl = user.AvatarUrl
                    },
                    metadata = metadata.ToString() // send combined logs
                }
            });
        }


        //send runner logs via 400 runner log data
        //public string SendRunnerLogData()
        //{
        //    var activityLog = PlayerGameStateManager.s_Instance?.m_ActivityTracker;
        //    if (activityLog == null)
        //    {
        //        IBDebug.LogError("[RunnerLog] ActivityTracker is NULL, skipping log submission.");
        //        return "";
        //    }
        //    // Local helper to sanitize TimeSpan
        //    TimeSpan SafeTimeSpan(TimeSpan ts)
        //    {
        //        return (ts < TimeSpan.Zero || ts.TotalHours > 24) ? TimeSpan.Zero : ts;
        //    }
        //    // sanitize travel durations
        //    foreach (var log in activityLog.m_Log)
        //    {
        //        if (log.m_PlayerGameState != null)
        //            log.m_PlayerGameState.m_TravelDuration = SafeTimeSpan(log.m_PlayerGameState.m_TravelDuration);
        //    }
        //    string activityJson = null;
        //    try
        //    {
        //        activityJson = JsonConvert.SerializeObject(
        //            activityLog,
        //            new JsonSerializerSettings
        //            {
        //                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
        //                NullValueHandling = NullValueHandling.Ignore,
        //                DateFormatHandling = DateFormatHandling.IsoDateFormat
        //            });
        //        IBDebug.LogCtx($"[RunnerLog] JSON len={activityJson.Length}", this);
        //        IBDebug.LogCtx(activityJson.Length > 2000 ? activityJson.Substring(0, 2000) + " ...(truncated)" : activityJson, this);

        //    }
        //    catch (System.Exception e)
        //    {
        //        IBDebug.LogError($"[RunnerLog] serialization FAILED: {e}");
        //    }
        //    // Messenger.SendFlutterMessage(new UFMessageRequest()
        //    // {
        //    //     id = (int)U2FMessageIds.RunnerLogData,
        //    //     //activityData = string.IsNullOrEmpty(activityJson) ? null : JObject.Parse(activityJson)
        //    //     activityData = activityJson
        //    // });

        //    return activityJson;
        //}

        public string SendRunnerLogData()
        {
            var activityLog = PlayerGameStateManager.s_Instance?.m_ActivityTracker;
            if (activityLog == null)
            {
                IBDebug.LogError("[RunnerLog] ActivityTracker is NULL, skipping log submission.");
                return "";
            }

            // Local helper to sanitize TimeSpan
            TimeSpan SafeTimeSpan(TimeSpan ts)
            {
                return (ts < TimeSpan.Zero || ts.TotalHours > 24) ? TimeSpan.Zero : ts;
            }

            // sanitize travel durations
            foreach (var log in activityLog.m_Log)
            {
                if (log.m_PlayerGameState != null)
                    log.m_PlayerGameState.m_TravelDuration = SafeTimeSpan(log.m_PlayerGameState.m_TravelDuration);
            }

            string activityJson = null;
            try
            {
                activityJson = JsonConvert.SerializeObject(
                    activityLog,
                    new JsonSerializerSettings
                    {
                        ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                        NullValueHandling = NullValueHandling.Ignore,
                        DateFormatHandling = DateFormatHandling.IsoDateFormat
                    });

                // Check if the log actually changed
                if (activityJson == _lastSentRunnerLogJson)
                {
                    IBDebug.LogCtx("[RunnerLog] No new data to send.", this);
                    return null; // nothing new
                }

                _lastSentRunnerLogJson = activityJson; // update last sent

                IBDebug.LogCtx($"[RunnerLog] JSON len={activityJson.Length}", this);
                IBDebug.LogCtx(activityJson.Length > 2000 ? activityJson.Substring(0, 2000) + " ...(truncated)" : activityJson, this);

            }
            catch (System.Exception e)
            {
                IBDebug.LogError($"[RunnerLog] serialization FAILED: {e}");
                return null;
            }

            return activityJson;
        }

        //ID 402 for metadata quiz log
        public string SendQuizLogData()
        {
            string quizJson = null;
            try
            {
                quizJson = JsonConvert.SerializeObject(
                    com.indibid.quizup.UFQuizLogger.LogData,
                    new JsonSerializerSettings
                    {
                        ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                        NullValueHandling = NullValueHandling.Ignore,
                        DateFormatHandling = DateFormatHandling.IsoDateFormat
                    });

                IBDebug.LogCtx($"[QuizLog] JSON len={quizJson.Length}", this);
                IBDebug.LogCtx(quizJson.Length > 2000 ? quizJson.Substring(0, 2000) + " ...(truncated)" : quizJson, this);
            }
            catch (System.Exception e)
            {
                IBDebug.LogError($"[QuizLog] serialization FAILED: {e}");
            }
            return quizJson;
        }



    }
}