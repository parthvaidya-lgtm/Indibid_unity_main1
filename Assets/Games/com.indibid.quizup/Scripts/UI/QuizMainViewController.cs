using System;
using System.Collections;
using System.Collections.Generic;
using com.indibid.quizup.Shared.Events;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static com.indibid.quizup.QuizManager;

namespace com.indibid.quizup
{
    public interface IQuizOptionDelegate
    {
        public void OnOptionSelected(string option, QuizOptionButton button, bool outOfTime = false);
    }

    public interface IQuizView
    {
        public void UpdateGlobalTime(int minutes, int seconds, int millis);
    }
    
    public class QuizMainViewController : UIViewController, IQuizOptionDelegate, IQuizView, ILifelineDelegate
    {
        private const string QUESTION_NUM_PREFIX = "Question";
        private const string QTIMER_ID = "question_timer";

        private long _currentQuestionStartTime; //added by PV
        public override string ViewID => nameof(QuizMainViewController);

        private readonly Dictionary<string, QuizOptionButton> m_OptionButtonMap = new Dictionary<string, QuizOptionButton>();
        private readonly Dictionary<string, QuizLifelineButton> m_LifelineButtonMap = new Dictionary<string, QuizLifelineButton>();
        private readonly Dictionary<string, Lifeline> m_LifelinesMap = new Dictionary<string, Lifeline>();

        [SerializeField] private TextMeshProUGUI m_GlobalTimerLabel;
        [SerializeField] private TextMeshProUGUI m_GlobalMillisTimerLabel;
        [SerializeField] private Button m_ExitButton;

        [Header("Question UI")] 
        [SerializeField] private TextMeshProUGUI m_QuestionNumberLabel;
        [SerializeField] private TextMeshProUGUI m_QuestionLabel;
        [SerializeField] private MMProgressBar m_QuestionTimerProgress;
        [SerializeField] private TextMeshProUGUI m_HintLabel;
        
        [Header("Options UI")]
        [SerializeField] private List<QuizOptionButton> m_OptionButtons;

        [Header("Score UI")]
        [SerializeField] private TextMeshProUGUI m_ScoreLabel;
        [SerializeField] private StreakBarView m_StreakBar;

        [Header("Lifelines")]
        [SerializeField] private List<QuizLifelineButton> m_LifelineButtons = new List<QuizLifelineButton>();

        [Header("Feedbacks")]
        [SerializeField] private MMF_Player m_CascadeFeedbacks;
        [SerializeField] private MMF_Player m_QuestionTimerLowFeedbacks;

        private Question m_CurrentQuestion;
        private LifelinesManager m_LifelinesManager;
        private int m_CurrentQuestionIndex;

        //private bool m_RunTimer;
        private readonly float m_Duration = GameConstants.QUESTION_DURATION;
        //private float m_ElapsedTime;


        

        private LifelinesManager LifelinesManager => m_LifelinesManager ??= GetComponent<LifelinesManager>();
        private List<Lifeline> Lifelines => LifelinesManager.Lifelines;

        private QuizTimer m_QuestionTimer;
        
        #region LIFECYCLE METHODS
        
        protected override void OnAwake()
        {
            base.OnAwake();
            m_ExitButton.onClick.AddListener(() => UI.ShowPopup(nameof(ExitPopupViewController), null));
        }

        private void InitializeViews()
        {
            ResetView();
        }

        protected override void OnOnEnable()
        {
            GSEventHandler.RegisterEvent(EventIds.Quiz.k_OnQuizOutOfTime, OnQuizOutOfTime);
            GSEventHandler.RegisterEvent<ScoreUpdateInfo>(EventIds.Quiz.k_OnScoreUpdate, OnScoreUpdate);
            base.OnOnEnable();
        }

        private void OnQuizOutOfTime()
        {
            PauseQuestionTimer(false);
            StopAndResetLowTimeFeedbacks();
            
            UI.ShowPopup(nameof(TimeUpScoreViewController), null);
            UI.HideView(ViewID);
            // TODO: Play out of time feedbacks
            // TODO: Play show score feedbacks
        }

        private void OnScoreUpdate(ScoreUpdateInfo scoreUpdateInfo)
        {
            m_ScoreLabel.text = $"{GetFormattedScore(scoreUpdateInfo.Score)}";
            m_StreakBar.UpdateBar(scoreUpdateInfo.TimeBonus);
        }

        private string GetFormattedScore(float score)
        {
            return score.ToString("N0");
        }

        protected override void OnOnDisable()
        {
            base.OnOnDisable();
            GSEventHandler.UnregisterEvent(EventIds.Quiz.k_OnQuizOutOfTime, OnQuizOutOfTime);
            GSEventHandler.UnregisterEvent<ScoreUpdateInfo>(EventIds.Quiz.k_OnScoreUpdate, OnScoreUpdate);
        }

        protected override void OnViewWillShow()
        {
            InitializeViews();
            SetNewQuestion(true);
            base.OnViewWillShow();
        }

        protected override void OnViewDidShow()
        {
            base.OnViewDidShow();
            ResetAndRunQuestionTimer();
            Quiz.RunGlobalTimer(true);
        }
        
        #endregion

        #region UI & DATA MANAGEMENT

        private void ResetView()
        {
            if (m_QuestionTimer == null)
            {
                m_QuestionTimer = Timers.AddTimer(QTIMER_ID, m_Duration);
                m_QuestionTimer.OnTimerTick += UpdateQuestionTimer;
                m_QuestionTimer.OnTimerOutOfTime += OutOfTime;
                m_QuestionTimer.OnTimerLowWarning += (timer) =>
                {
                    if (m_QuestionTimerLowFeedbacks != null)
                        m_QuestionTimerLowFeedbacks.PlayFeedbacks();
                };
            }
            
            m_CurrentQuestion = null;
            m_CurrentQuestionIndex = 0;
            m_GlobalTimerLabel.text = "--:--:---";
            m_QuestionNumberLabel.text = GetQuestionNumberText(m_CurrentQuestionIndex);
            m_QuestionLabel.text = "Loading question...";
            m_ScoreLabel.text = "0";
            m_StreakBar.ResetBar();
            
            ResetQuestionTimer();
            ToggleHint(false);

            m_OptionButtonMap.Clear();
            foreach (var button in m_OptionButtons)
            {
                m_OptionButtonMap.Add(button.ButtonId, button);
                button.SetData($"Option {button.ButtonId}");
                button.Delegate = this;
            }
            
            ResetLifelines();
        }

        private void ResetLifelines()
        {
            m_LifelinesMap.Clear();
            foreach (var lifeline in Lifelines)
            {
                m_LifelinesMap.Add(lifeline.Id, lifeline);
                lifeline.Used = false;
                lifeline.Delegate = this;
            }
            
            m_LifelineButtonMap.Clear();
            foreach (var button in m_LifelineButtons)
            {
                m_LifelineButtonMap.Add(button.LifelineId, button);
                button.ResetButton();
                button.SetData(m_LifelinesMap[button.LifelineId]);
            }
        }
        
        private void SetNewQuestion(bool countQuestion)
        {
            m_CurrentQuestion = Quiz.NextQuestion(countQuestion);
            m_CurrentQuestionIndex++;
            SetData(m_CurrentQuestion);

            _currentQuestionStartTime = UFQuizLogger.MarkQuestionStart(); //added by PV
        }
        
        public void SetData(Question question)
        {
            SetViews(question);
        }

        private void SetViews(Question question)
        {
            m_QuestionNumberLabel.text = GetQuestionNumberText(m_CurrentQuestionIndex);
            m_QuestionLabel.text = question.QuestionText;
            m_QuestionTimerProgress.SetBar01(1f);

            foreach (var button in m_OptionButtons)
            {
                var answer = question.Options[button.ButtonId];
                button.SetData(answer);
                button.Enable();
            }

            SetLifelineStates();
        }

        private void SetLifelineStates()
        {
            foreach (var lifeline in Lifelines)
            {
                lifeline.OnNewQuestion();
            }

            foreach (var button in m_LifelineButtons)
            {
                var lifeline = m_LifelinesMap[button.LifelineId];
                if (lifeline.Used)
                    button.Disable();
                else
                    button.Enable();
            }
        }
        
        public string GetQuestionNumberText(int index)
        {
            return $"{QUESTION_NUM_PREFIX} {index}";
        }
        
        public void OnOptionSelected(string option, QuizOptionButton button, bool outOfTime = false)
        {
            if (!outOfTime)
                PauseQuestionTimer(false);
            DisableLifelines();
            DisableOptions();
            StartCoroutine(OptionSelect_Co(option, button, outOfTime));
        }

        private void DisableOptions()
        {
            foreach (var b in m_OptionButtonMap.Values)
            {
                b.Disable();
            }
        }

        private void DisableLifelines()
        {
            foreach (var button in m_LifelineButtons)
            {
                button.Disable();
            }
        }

        private IEnumerator OptionSelect_Co(string option, QuizOptionButton button, bool outOfTime)
        {
            StopAndResetLowTimeFeedbacks();
            m_CurrentQuestion.Result.TimeTaken = Mathf.Min(m_Duration, m_QuestionTimer.ElapsedTime);
            
            bool isCorrect = m_CurrentQuestion.IsCorrectAnswer(option);
            m_CurrentQuestion.Result.IsCorrect = !outOfTime && isCorrect;
            
            GSEventHandler.ExecuteEvent<QuestionResult>(EventIds.Quiz.k_OnQuestionResult, m_CurrentQuestion.Result);

            ////  Log the answer here by parth
            //UFQuizLogger.AddAnswer(
            //m_CurrentQuestion.Id.ToString(),
            //m_CurrentQuestion.Difficulty,
            //option,
            //!outOfTime && isCorrect,
            //_currentQuestionStartTime
            //   );

            Debug.Log($"[QUIZ LOG DEBUG] CurrentStreak in controller: {m_StreakBar.CurrentStreak}");

            UFQuizLogger.AddAnswer(
            m_CurrentQuestion.Id.ToString(),
            m_CurrentQuestion.Difficulty,
            option,
            !outOfTime && isCorrect,
            _currentQuestionStartTime,
            m_StreakBar.CurrentStreak + (isCorrect ? 1 : 0)   //  cumulative streak
            );


            if (isCorrect)
            {
                if (!outOfTime)
                {
                    m_CascadeFeedbacks.PlayFeedbacks();
                    yield return button.PlayCorrectFeedbacks_Co(false);
                }
            }
            else
            {
                m_StreakBar.DropCooldown();
                yield return button.PlayWrongFeedbacks_Co();
                /*button.PlayWrongAnswerFeedbacks();
                yield return new WaitForSeconds(0.1f);
                yield return StartCoroutine(m_OptionButtonMap[m_CurrentQuestion.CorrectOption].PlayCorrectFeedbacks_Co(true));*/
            }

            yield return new WaitForSeconds(0.75f);
            MoveNext();
        }

        private void StopAndResetLowTimeFeedbacks()
        {
            if (m_QuestionTimerLowFeedbacks != null && m_QuestionTimerLowFeedbacks.IsPlaying)
            {
                m_QuestionTimerLowFeedbacks.StopFeedbacks();
                m_QuestionTimerLowFeedbacks.RestoreInitialValues();
            }
        }

        private void MoveNext(bool countQuestion = true)
        {
            if (Quiz.Status != QuizStatus.Ready && Quiz.Status != QuizStatus.InProgress)
                return;
            
            SetNewQuestion(countQuestion);
            ResetQuestionTimer();
            ResumeAllTimers();
        }

        #endregion

        #region TIMER

        private void ResetAndRunQuestionTimer()
        {
            ResetQuestionTimer();
            RunQuestionTimer(false);
        }

        private void RunQuestionTimer(bool runGlobalTimer)
        {
            m_QuestionTimer.Resume();
            GSEventHandler.ExecuteEvent(EventIds.Quiz.k_OnRunTimer, runGlobalTimer);
        }
        
        private void UpdateQuestionTimer(QuizTimer timer)
        {
            m_QuestionTimerProgress.SetBar01(timer.TimeRemaining / timer.Duration);
        }

        public void UpdateGlobalTime(int minutes, int seconds, int millis)
        {
            m_GlobalTimerLabel.text = $"{minutes:00}:{seconds:00}.";
            m_GlobalMillisTimerLabel.text = $"{millis:00}";

            Debug.Log($"[QUIZ TIMER] Remaining time: {minutes:D2}:{seconds:D2}.{millis:D2}");
        }

        private void OutOfTime(QuizTimer timer)
        {
            var button = m_OptionButtons.Find(b => b.ButtonId == m_CurrentQuestion.CorrectOption);
            OnOptionSelected(button.ButtonId, button, true);
        }

        private void PauseQuestionTimer(bool pauseGlobalTimer)
        {
            m_QuestionTimer.Pause();
            GSEventHandler.ExecuteEvent(EventIds.Quiz.k_OnPauseTimer, pauseGlobalTimer);
        }

        private void ResetQuestionTimer()
        {
            //m_ElapsedTime = m_Duration;
            m_QuestionTimer.Reset();
            m_QuestionTimerProgress.SetBar01(1f);
        }

        #endregion

        public Question CurrentQuestion => m_CurrentQuestion;
        public IReadOnlyList<QuizOptionButton> OptionButtons => m_OptionButtons;
        public IQuizView QuizUI => this;

        public void OnLifelineUsed(string lifelineId)
        {
            Debug.Log($"[QUIZ LOG] Lifeline used: {lifelineId} at {_currentQuestionStartTime}");
            m_CurrentQuestion.Result.LifelinesUsed++;
            UFQuizLogger.AddLifeline(lifelineId);
            //// Log lifeline usage
            //UFQuizLogger.AddLifeline(
            //    m_CurrentQuestion.Id.ToString(),
            //    m_CurrentQuestion.Difficulty,
            //    lifelineId,
            //    _currentQuestionStartTime
            //);
        }
        
        public void PauseTimers(bool pauseGlobalTimer)
        {
            PauseQuestionTimer(pauseGlobalTimer);
            m_StreakBar.PauseAllTimers();
        }

        public void ResumeAllTimers()
        {
            m_StreakBar.RunAllTimers();
            RunQuestionTimer(true);
        }

        public void DeactivateOptions(params string[] options)
        {
            foreach (var option in options)
            {
                m_OptionButtonMap[option].Deactivate();
            }
        }

        public void ChangeQuestion()
        {
            MoveNext(false);
        }

        public void ToggleHint(bool show)
        {
            if (show)
                ShowHint(m_CurrentQuestion.Hint);
            else
                HideHint();
        }

        private void ShowHint(string hint)
        {
            m_HintLabel.text = hint;
            m_HintLabel.gameObject.SetActive(true);
        }

        private void HideHint()
        {
            m_HintLabel.text = "";
            m_HintLabel.gameObject.SetActive(false);
        }
    }
}
