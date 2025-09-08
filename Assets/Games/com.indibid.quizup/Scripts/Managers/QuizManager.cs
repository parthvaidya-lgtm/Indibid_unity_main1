using System;
using System.Collections;
using System.Collections.Generic;
using com.indibid.quizup.Shared.Events;
using IndibidSdk.Runtime.Core;
using IndibidSdk.Runtime.Events;
using IndibidSdk.Runtime.Utilities;
using MoreMountains.Feedbacks;
using Newtonsoft.Json;
using UnityEngine;
using Random = UnityEngine.Random;

namespace com.indibid.quizup
{
    public enum QuizStatus
    {
        NotBegun,
        LoadingQuestions,
        Ready,
        InProgress,
        OutOfTime,
        Ended
    }
    
    public interface IQuizModule { }

    public interface IQuizManager : IQuizModule
    {
        public IBGameMode GameMode { get; }
        public QuizStatus Status { get; }
        public Question NextQuestion(bool countQuestion);
        public void RunGlobalTimer(bool reset);
    }


    //added by parth
    public interface IQuestionProvider
    {
        IEnumerator LoadQuestions(Action<QuestionBankData> onComplete, Action<string> onError);
    }

    public static class QuizDataBus
    {
        // If set, QuizManager uses this instead of Resources/all_questions.json
        public static string OverrideQuestionBankJson;
    }

    public class QuizState
    {
        public Question CurrentQuestion;
        public QuizStatus Status;

        public void Reset()
        {
            Status = QuizStatus.Ready;
            CurrentQuestion = null;
        }
    }
    
    [DefaultExecutionOrder(-9999)]
    public class QuizManager : MonoBehaviour, IQuizManager
    {
        private static QuizManager s_Instance;
        private static QuizManager Instance => s_Instance;

        [Range(3f, 10f)]
        [SerializeField] private int m_TimerLowThreshold = 10;

        public static IQuizManager Quiz => Instance;
        
        private static IUiManager s_Ui;
        public static IUiManager UI => s_Ui ??= Instance.GetManager<IUiManager>();

        private static ITimeManager s_Timers;
        public static ITimeManager Timers => s_Timers ??= Instance.GetManager<ITimeManager>();
        
        private static IScoreManager s_Score;
        public static IScoreManager Score => s_Score ??= Instance.GetManager<IScoreManager>(); 
        
        private Dictionary<Type, IQuizModule> m_Managers = new Dictionary<Type, IQuizModule>();
        
        private const string m_QuestionBankFileName = "all_questions";
        private TextAsset m_QuestionBankFile;
        private QuestionBankData m_QuestionBank;
        private readonly List<QuestionData> m_CompletedQuestionDatas = new List<QuestionData>();
        private Dictionary<string, List<QuestionData>> m_QuestionBankCategorized;
        private int m_TotalQuestionsAsked = 0;

        private readonly QuizState State = new QuizState();
        public Question CurrentQuestion { get => State.CurrentQuestion; private set => State.CurrentQuestion = value; }
        public QuizStatus Status {get => State.Status; private set => State.Status = value; }
        public IBGameMode GameMode { get; private set; }

        public float m_QuizDuration = GameConstants.QUIZ_DURATION;


        private IQuizView m_QuizView;

        private QuizTimer m_QuizTimer;
        private float m_PausedTime;

        [Header("Quiz Global Feedbacks")]
        [SerializeField] private MMF_Player m_TimerLowFeedbacks;
        

        public static void RegisterManager<T>(T manager) where T : class, IQuizModule
        {
            if (!Instance.m_Managers.TryAdd(typeof(T), manager))
            {
                Debug.LogError($"{Instance.GetType().Name}: Manager of type {typeof(T).Name} already registered. Cannot register another");
            }
        }

        private T GetManager<T>() where T : class, IQuizModule
        {
            if (m_Managers.TryGetValue(typeof(T), out var manager))
                return manager as T;
            return null;
        }

        //private void Awake()
        //{
        //    if (s_Instance == null)
        //    {
        //        s_Instance = this;
        //        RegisterManager<IQuizManager>(s_Instance);
        //        StartCoroutine(LoadQuestionBank_Co());
        //    }
        //    else
        //        Destroy(gameObject);
        //}

        private void Awake()
        {
            if (s_Instance == null)
            {
                s_Instance = this;
                RegisterManager<IQuizManager>(s_Instance);

                // instead of starting LoadQuestionBank_Co() immediately:
                StartCoroutine(BootstrapThenLoad());
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private IEnumerator BootstrapThenLoad()
        {
            yield return WaitForManagersReady();     // <— wait here
            yield return LoadQuestionBank_Co();      // your existing loader (Option B inside)
        }

        private IEnumerator WaitForManagersReady(float timeoutSeconds = 8f)
        {
            float t = 0f;

            // Spin until UI, Timers, Score are all registered by their own Awake/OnEnable
            while ((UI == null || Timers == null || Score == null) && t < timeoutSeconds)
            {
                t += Time.unscaledDeltaTime;   // unscaled so pausing won’t freeze us
                yield return null;
            }

            if (UI == null || Timers == null || Score == null)
            {
                if (UI == null) IBDebug.LogErrorCtx("QuizManager: UI manager not ready (timeout)", this);
                if (Timers == null) IBDebug.LogErrorCtx("QuizManager: Time manager not ready (timeout)", this);
                if (Score == null) IBDebug.LogErrorCtx("QuizManager: Score manager not ready (timeout)", this);
                yield break; // abort cleanly; don’t attempt StartQuiz
            }
        }

        private void OnEnable()
        {
            GSEventHandler.RegisterEvent<bool>(EventIds.Quiz.k_OnPauseTimer, OnPauseTimerEvent);
            GSEventHandler.RegisterEvent<bool>(EventIds.Quiz.k_OnRunTimer, OnRunTimerEvent);
            GSEventHandler.RegisterEvent(EventIds.Quiz.k_OnRetryQuiz, StartQuiz);
        }

        private void OnDisable()
        {
            GSEventHandler.UnregisterEvent<bool>(EventIds.Quiz.k_OnPauseTimer, OnPauseTimerEvent);
            GSEventHandler.UnregisterEvent<bool>(EventIds.Quiz.k_OnRunTimer, OnRunTimerEvent);
            GSEventHandler.UnregisterEvent(EventIds.Quiz.k_OnRetryQuiz, StartQuiz);
        }

        private void OnPauseTimerEvent(bool pauseGlobalTimer)
        {
            if (pauseGlobalTimer)
                PauseGlobalTimer();
        }

        private void OnRunTimerEvent(bool runGlobalTimer)
        {
            if (runGlobalTimer)
                RunGlobalTimer(false);
        }


        //old logic
        //private IEnumerator LoadQuestionBank_Co()
        //{
        //    Status = QuizStatus.LoadingQuestions;
        //    GameMode = IBSdk.GameData?.GameInfo?.Mode ?? IBGameMode.Practice;

        //    var request = Resources.LoadAsync<TextAsset>(m_QuestionBankFileName);

        //    yield return request;

        //    if (request.asset == null)
        //    {
        //        Debug.LogError($"{GetType().Name}: No question bank file found at resources path Resources/{m_QuestionBankFileName}");
        //        yield break;
        //    }

        //    m_QuestionBankFile = (TextAsset)request.asset;
        //    m_QuestionBank = JsonConvert.DeserializeObject<QuestionBankData>(m_QuestionBankFile.text);
        //    m_QuestionBankCategorized = m_QuestionBank.GetCategorizedByDifficulty();

        //    GSEventHandler.ExecuteEvent(EventIds.Quiz.k_OnQuestionBankLoaded);
        //    yield return new WaitForSeconds(2.5f);
        //    IBSdkEvents.ExecuteEvent(IBEvents.k_OnGameStarted, new IBGameStartInfo());
        //    StartQuiz();
        //}


        // Added by Parth
        //private IEnumerator LoadQuestionBank_Co()
        //{
        //    Status = QuizStatus.LoadingQuestions;
        //    GameMode = IBSdk.GameData?.GameInfo?.Mode ?? IBGameMode.Practice;

        //    IQuestionProvider provider = new DummyServerQuestionProvider();

        //    yield return provider.LoadQuestions(
        //        (questionBank) =>
        //        {
        //            m_QuestionBank = questionBank;
        //            m_QuestionBankCategorized = m_QuestionBank.GetCategorizedByDifficulty();

        //            GSEventHandler.ExecuteEvent(EventIds.Quiz.k_OnQuestionBankLoaded);
        //            StartCoroutine(StartQuizDelayed());
        //        },
        //        (error) =>
        //        {
        //            Debug.LogError($"{GetType().Name}: Failed to load questions -- {error}");
        //        });
        //}

        //private IEnumerator LoadQuestionBank_Co()
        //{
        //    Status = QuizStatus.LoadingQuestions;
        //    GameMode = IBSdk.GameData?.GameInfo?.Mode ?? IBGameMode.Practice;

        //    if (!string.IsNullOrEmpty(QuizDataBus.OverrideQuestionBankJson))
        //    {
        //        // no yield here
        //        try
        //        {
        //            m_QuestionBank = Newtonsoft.Json.JsonConvert.DeserializeObject<QuestionBankData>(
        //                QuizDataBus.OverrideQuestionBankJson,
        //                new Newtonsoft.Json.JsonSerializerSettings
        //                {
        //                    MissingMemberHandling = Newtonsoft.Json.MissingMemberHandling.Ignore,
        //                    NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore,
        //                    DateParseHandling = Newtonsoft.Json.DateParseHandling.None
        //                });
        //        }
        //        catch (System.Exception e)
        //        {
        //            Debug.LogError($"{GetType().Name}: parse/load failed (override): {e}");
        //            yield break;
        //        }
        //    }
        //    else
        //    {
        //        // load the TextAsset asynchronously
        //        var req = Resources.LoadAsync<TextAsset>("all_questions");
        //        yield return req;   // << safe because we’re outside try/catch

        //        if (req.asset == null)
        //        {
        //            Debug.LogError($"{GetType().Name}: No question bank at Resources/all_questions");
        //            yield break;
        //        }

        //        try
        //        {
        //            var ta = (TextAsset)req.asset;
        //            m_QuestionBank = Newtonsoft.Json.JsonConvert.DeserializeObject<QuestionBankData>(ta.text);
        //        }
        //        catch (System.Exception e)
        //        {
        //            Debug.LogError($"{GetType().Name}: parse/load failed (resource): {e}");
        //            yield break;
        //        }
        //    }

        //    // common checks
        //    if (m_QuestionBank?.questions == null || m_QuestionBank.questions.Count == 0)
        //    {
        //        Debug.LogError($"{GetType().Name}: Question bank empty/invalid.");
        //        yield break;
        //    }

        //    m_QuestionBankCategorized = m_QuestionBank.GetCategorizedByDifficulty();

        //    // fire and start
        //    GSEventHandler.ExecuteEvent(EventIds.Quiz.k_OnQuestionBankLoaded);
        //    IBSdkEvents.ExecuteEvent(IBEvents.k_OnGameStarted, new IBGameStartInfo());
        //    StartQuiz();
        //}

        //new logic
        private IEnumerator LoadQuestionBank_Co()
        {
            Status = QuizStatus.LoadingQuestions;
            GameMode = IBSdk.GameData?.GameInfo?.Mode ?? IBGameMode.Practice;

            if (string.IsNullOrEmpty(QuizDataBus.OverrideQuestionBankJson))
            {
                Debug.LogError("[Quiz] Expected Flutter questionBankJson, but it was null/empty. (Test mode)");
                yield break; // no fallback during test
            }

            try
            {
                m_QuestionBank = Newtonsoft.Json.JsonConvert.DeserializeObject<QuestionBankData>(
                    QuizDataBus.OverrideQuestionBankJson);
                Debug.Log("[Quiz] Source: Flutter override (questionBankJson)");
            }
            catch (Exception e)
            {
                Debug.LogError($"[Quiz] Override parse failed: {e}");
                yield break;
            }

            if (m_QuestionBank?.questions == null || m_QuestionBank.questions.Count == 0)
            {
                Debug.LogError("[Quiz] Question bank empty/invalid.");
                yield break;
            }

            m_QuestionBankCategorized = m_QuestionBank.GetCategorizedByDifficulty();
            GSEventHandler.ExecuteEvent(EventIds.Quiz.k_OnQuestionBankLoaded);
            IBSdkEvents.ExecuteEvent(IBEvents.k_OnGameStarted, new IBGameStartInfo());
            StartQuiz();
        }


        private IEnumerator StartQuizDelayed()
        {
            yield return new WaitForSeconds(2.5f);
            IBSdkEvents.ExecuteEvent(IBEvents.k_OnGameStarted, new IBGameStartInfo());
            StartQuiz();
        }

        private void StartQuiz()
        {
            try
            {
                m_QuizDuration = 30f; // temporary override added by PV
                if (m_QuizTimer == null)
                {
                    m_QuizTimer = Timers.AddTimer("quiz_timer", m_QuizDuration, 1f, true);
                    m_QuizTimer.TimerLowThreshold = (float)m_TimerLowThreshold;
                    m_QuizTimer.OnTimerTick += OnTimerTick;
                    m_QuizTimer.OnTimerEveryUpdate += OnGlobalTimerEveryUpdate;
                    m_QuizTimer.OnTimerOutOfTime += QuizOutOfTime;
                }

                ResetQuestions();
                State.Reset();
                m_QuizView = UI.ShowView(nameof(QuizMainViewController), nameof(LoadingViewController)) as IQuizView;
                OnTimerTick(m_QuizTimer);
                OnGlobalTimerEveryUpdate(m_QuizTimer);
                IBSdkEvents.ExecuteEvent(IBEvents.k_OnGameSessionStarted, new IBGameSessionStartInfo());
                Status = QuizStatus.InProgress;
            }
            catch (NullReferenceException nullEx)
            {
                if (m_QuizTimer == null)
                    IBDebug.LogErrorCtx($"Quiz timer is null", this);
                if (State == null)
                    IBDebug.LogErrorCtx($"State is null", this);
                if (UI == null)
                    IBDebug.LogErrorCtx($"UI is null", this);
                if (Timers == null)
                    IBDebug.LogErrorCtx($"Timers is null", this);
                IBDebug.LogErrorCtx(nullEx.ToString(), this);

            }
            catch (Exception e)
            {
                IBDebug.LogErrorCtx(e.ToString(), this);
            }
        }

        public void RunGlobalTimer(bool reset)
        {
            if (reset)
                ResetGlobalTimer();
            m_QuizTimer.Resume();
        }

        private void OnGlobalTimerEveryUpdate(QuizTimer timer)
        {
            var timeRemaining = timer.TimeRemaining;
            // Round to avoid floating-point precision issues
            int totalSeconds = Mathf.RoundToInt(timeRemaining);  
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            int milliseconds = Mathf.FloorToInt((timeRemaining * 100) % 100);
            m_QuizView.UpdateGlobalTime(minutes, seconds, milliseconds);
        }

        private void OnTimerTick(QuizTimer timer)
        {
            if (m_QuizTimer.TimeLowWarningSent && m_TimerLowFeedbacks != null)
            {
                m_TimerLowFeedbacks.PlayFeedbacks();
            }
        }

        private void QuizOutOfTime(QuizTimer timer)
        {
            Status = QuizStatus.OutOfTime;
            StopGlobalTimer();
            GSEventHandler.ExecuteEvent(EventIds.Quiz.k_OnQuizOutOfTime);
            m_QuizView.UpdateGlobalTime(0, 0, 0);
        }

        public void PauseGlobalTimer()
        {
            m_QuizTimer.Pause();
        }

        private void StopGlobalTimer()
        {
            //m_QuizTimer.Stop();
        }

        private void ResetGlobalTimer()
        {
            m_QuizTimer.Reset();
        }

        private Question SelectQuestion()
        {
            var questionData = GetRandomQuestion(); 
            CurrentQuestion = new Question(questionData);
            CurrentQuestion.ShuffleOptions();
            return CurrentQuestion;
        }
        
        private Question SelectQuestion(bool countQuestion)
        {
            string difficulty = GetCurrentDifficulty();
            var questionData = GetRandomQuestionByDifficulty(difficulty);
            CurrentQuestion = new Question(questionData);
            CurrentQuestion.ShuffleOptions();
            if (countQuestion)
                m_TotalQuestionsAsked++;
            
            Debug.Log($"Question {m_TotalQuestionsAsked} difficulty {difficulty}");
            //add quiz logs
            UFQuizLogger.MarkQuestionStart();

            return CurrentQuestion;
        }

        private QuestionData GetRandomQuestion()
        {
            var index = Random.Range(0, m_QuestionBank.questions.Count);
            var data = m_QuestionBank.questions[index];
            m_CompletedQuestionDatas.Add(data);
            m_QuestionBank.questions.Remove(data);
            return data;
        }
        
        private string GetCurrentDifficulty()
        {
            return m_TotalQuestionsAsked switch
            {
                < 12 => QuestionDiff.EASY,
                < 24 => QuestionDiff.MEDIUM,
                _ => QuestionDiff.HARD
            };
        }

        private QuestionData GetRandomQuestionByDifficulty(string difficulty)
        {
            if (m_QuestionBankCategorized.TryGetValue(difficulty, out var questions) && questions.Count > 0)
            {
                int index = Random.Range(0, questions.Count);
                var data = questions[index];
        
                m_CompletedQuestionDatas.Add(data);
                questions.RemoveAt(index); // Remove to avoid repetition
                return data;
            }
            
            return null; // If no questions left in the category
        }

        private void ResetQuestions()
        {
            foreach (var question in m_CompletedQuestionDatas)
            {
                m_QuestionBankCategorized[question.difficulty_level].Add(question);
                m_QuestionBank.questions.Add(question);
            }

            m_TotalQuestionsAsked = 0;
            m_CompletedQuestionDatas.Clear();
        }

        public Question NextQuestion(bool countQuestion)
        {
            return SelectQuestion(countQuestion);
        }

        private void Clear()
        {
            s_Timers = null;
            s_Ui = null;
            s_Score = null;
            
            s_Instance = null;
            m_Managers.Clear();
            m_Managers = null;
        }

        private void OnDestroy()
        {
            Clear();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
#if UNITY_EDITOR
            HandlePause(!hasFocus);
#endif
        }

        private void OnApplicationPause(bool isPaused)
        {
            if (!Application.isEditor)
            {
                IBDebug.LogCtx($"Handling paused state -- paused: {isPaused}", this);
                HandlePause(isPaused);
            }
        }

        private void HandlePause(bool isPaused)
        {
            if (isPaused)
            {
                m_PausedTime = Time.realtimeSinceStartup;
                IBDebug.LogCtx($"Pause time: {m_PausedTime}", this);
                Timers.PauseAllTimers();
            }
            else
            {
                var resumeTime = Time.realtimeSinceStartup;
                var deltaTime = resumeTime - m_PausedTime;
                IBDebug.LogCtx($"Resume time: {resumeTime} -- delta time: {deltaTime}", this);
                Timers.UpdateAllTimers(deltaTime);
                Timers.ResumeAllTimers();
            }
        }
    }
}