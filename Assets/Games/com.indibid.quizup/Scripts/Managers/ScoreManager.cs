using System;
using System.Collections;
using System.Collections.Generic;
using com.indibid.quizup.Shared.Events;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace com.indibid.quizup
{
    public interface IScoreManager : IQuizModule
    {
        public float Score { get; }
        public int CorrectAnswers { get; }
        public int WrongAnswers { get; }
    }

    public class ScoreUpdateInfo
    {
        public float DeltaScore { get; set; }
        public float Score { get; set; }
        public float TimeBonus { get; set; }
    }
    
    public class ScoreManager : MonoBehaviour, IScoreManager
    {
        private const float BASE_POINTS = 100f;
        private const float MIN_BASE_POINTS = 50f;
        private const float LIFELINE_PENALTY = 5f;
        private const float WRONG_ANSWER_PENALTY = 50f;
        private const float TIME_BONUS_LOWER_BOUND = 5f;
        private const float TIME_BONUS_UPPER_BOUND = GameConstants.QUESTION_DURATION - 3f;
        
        private static ScoreManager s_Instance;
        private static ScoreManager Instance => s_Instance;
        
        private int m_StreakMultiplier = 1;

        public float Score { get; private set; }
        public int CorrectAnswers { get; private set; }
        public int WrongAnswers { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                s_Instance = this;
                QuizManager.RegisterManager<IScoreManager>(this);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void OnEnable()
        {
            GSEventHandler.RegisterEvent<QuestionResult>(EventIds.Quiz.k_OnQuestionResult, OnQuestionResult);
            GSEventHandler.RegisterEvent<int>(EventIds.Quiz.k_OnStreakUpdate, OnStreakUpdate);
            GSEventHandler.RegisterEvent(EventIds.Quiz.k_OnRetryQuiz, OnRetryQuiz);
        }

        private void OnDisable()
        {
            GSEventHandler.UnregisterEvent<QuestionResult>(EventIds.Quiz.k_OnQuestionResult, OnQuestionResult);
            GSEventHandler.UnregisterEvent<int>(EventIds.Quiz.k_OnStreakUpdate, OnStreakUpdate);
            GSEventHandler.UnregisterEvent(EventIds.Quiz.k_OnRetryQuiz, OnRetryQuiz);
        }

        private void OnStreakUpdate(int multiplier)
        {
            m_StreakMultiplier = multiplier;
        }

        private void OnQuestionResult(QuestionResult result)
        {
            var updatedScore = 0f;
            var wrongAnswerPenalty = 0f;
            
            float timeInterpolation = Mathf.Clamp((result.TimeTaken - TIME_BONUS_LOWER_BOUND) / (TIME_BONUS_UPPER_BOUND - TIME_BONUS_LOWER_BOUND), 0f, 1f);
            float timeBonus = 0f;
            
            if (result.IsCorrect)
            {
                float basePoints = Mathf.Lerp(MIN_BASE_POINTS, BASE_POINTS, 1f - timeInterpolation);
                var lifelinePenalty = LIFELINE_PENALTY * result.LifelinesUsed;
                updatedScore += basePoints - lifelinePenalty;
                timeBonus = 1f - timeInterpolation;
                CorrectAnswers++;
            }
            else
            {
                wrongAnswerPenalty = WRONG_ANSWER_PENALTY;
                WrongAnswers++;
            }
            
            Score = Mathf.Max(Score + (updatedScore * m_StreakMultiplier) - wrongAnswerPenalty, 0f);

            var scoreUpdateInfo = new ScoreUpdateInfo()
            {
                DeltaScore = updatedScore,
                Score = Score,
                TimeBonus = timeBonus
            };
            
            GSEventHandler.ExecuteEvent(EventIds.Quiz.k_OnScoreUpdate, scoreUpdateInfo);
        }

        private void OnRetryQuiz()
        {
            Score = 0;
            CorrectAnswers = 0;
            WrongAnswers = 0;
        }
    }
}
