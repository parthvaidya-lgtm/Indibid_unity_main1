using System.Collections;
using System.Collections.Generic;
using com.indibid.quizup.Shared.Events;
using IndibidSdk.Runtime.Core;
using IndibidSdk.Runtime.Events;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

using static com.indibid.quizup.QuizManager;

namespace com.indibid.quizup
{
    public class TimeUpScoreViewController : UIPopupViewController
    {
        public override string ViewID => nameof(TimeUpScoreViewController);

        [SerializeField] private TextMeshProUGUI m_ScoreLabel;
        [SerializeField] private TextMeshProUGUI m_CorrectAnswerLabel;
        [SerializeField] private TextMeshProUGUI m_WrongAnswerLabel;
        [SerializeField] private Button m_ContinueButton;
        [SerializeField] private Button m_RetryButton;

        protected override void OnAwake()
        {
            base.OnAwake();
            m_ContinueButton.onClick.AddListener(OnContinueClicked);

            var canRetry = Quiz.GameMode == IBGameMode.Practice;
            m_RetryButton.gameObject.SetActive(canRetry);
            if (canRetry)
            {
                m_RetryButton.onClick.AddListener(OnRetryClicked);
            }
        }

        protected override void OnViewWillShow()
        {
            m_ScoreLabel.text = $"{GetFormattedScore(Score.Score)}";
            m_CorrectAnswerLabel.text = $"Correct Answers: <color=#10b981>{GetFormattedScore(Score.CorrectAnswers)}</color>";
            m_WrongAnswerLabel.text = $"Wrong Answers: <color=#10b981>{GetFormattedScore(Score.WrongAnswers)}</color>";
            base.OnViewWillShow();
        }

        protected override void OnViewDidShow()
        {
            base.OnViewDidShow();
            IBSdkEvents.ExecuteEvent(IBEvents.k_OnGameSessionEnded, new IBGameEndedInfo());
        }

        private string GetFormattedScore(float score)
        {
            return score.ToString("N0");
        }

        private void OnContinueClicked()
        {
            IBSdkEvents.ExecuteEvent(IBEvents.k_OnQuitButtonPressed, new IBGameSessionQuitInfo()
            {
                Score = Mathf.Round(Score.Score)

            });
        }

        private void OnRetryClicked()
        {
            IBSdkEvents.ExecuteEvent(IBEvents.k_OnReplayButtonPressed, new IBGameSessionReplayInfo()
            {
                Score = Score.Score
            });
            
            UI.HidePopup(this);
            StartCoroutine(WaitForRetry_Co());
        }

        private IEnumerator WaitForRetry_Co()
        {
            yield return new WaitForSeconds(m_HideFeedbacks.TotalDuration);
            GSEventHandler.ExecuteEvent(EventIds.Quiz.k_OnRetryQuiz);
        }
    }
}
