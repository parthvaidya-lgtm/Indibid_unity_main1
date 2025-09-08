using System;
using System.Collections;
using System.Collections.Generic;
using com.indibid.quizup.Shared.Events;
using MoreMountains.Feedbacks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.indibid.quizup
{
    [RequireComponent(typeof(Button))]
    [DisallowMultipleComponent]
    public class QuizOptionButton : UIButton
    {
        [SerializeField] private string m_ButtonId;
        
        [SerializeField] private CanvasGroup m_CanvasGroup;
        [SerializeField] private TextMeshProUGUI m_OptionLabel;
        
        [SerializeField] private MMF_Player m_CorrectFeedbacks;
        [SerializeField] private MMF_Player m_CorrectDisplayFeedbacks;
        [SerializeField] private MMF_Player m_WrongFeedbacks;

        public IQuizOptionDelegate Delegate { get; set; }
        public string ButtonId => m_ButtonId;

        private bool m_IsActive = true;

        public void SetData(string option)
        {
            m_OptionLabel.text = option;
            ResetFeedbacks();
        }

        protected override void OnClickedInternal()
        {
            Interactable = false;
            
            Debug.Log($"{GetType().Name}: Option {ButtonId} clicked");
            //StartCoroutine(Click_Co());
            Delegate?.OnOptionSelected(ButtonId, this);
            if (m_ClickFeedbacks != null)
            {
                var coroutine = m_ClickFeedbacks.PlayFeedbacksCoroutine(m_ClickFeedbacks.transform.position);
                StartCoroutine(Click_Co(coroutine));
            }
        }

        private IEnumerator Click_Co(IEnumerator clickCoroutine)
        {
            yield return clickCoroutine;
        }

        public void PlayCorrectAnswerFeedbacks(bool onlyDisplay)
        {
            if (!onlyDisplay)
                m_CorrectFeedbacks.PlayFeedbacks();
            else
                m_CorrectDisplayFeedbacks.PlayFeedbacks();
        }

        public IEnumerator PlayCorrectFeedbacks_Co(bool onlyDisplay)
        {
            if (!onlyDisplay)
                yield return m_CorrectFeedbacks.PlayFeedbacksCoroutine(m_CorrectFeedbacks.transform.position);
            else
                yield return m_CorrectDisplayFeedbacks.PlayFeedbacksCoroutine(m_CorrectDisplayFeedbacks.transform.position);
        }

        public void PlayWrongAnswerFeedbacks()
        {
            m_WrongFeedbacks.PlayFeedbacks();
        }
        
        public IEnumerator PlayWrongFeedbacks_Co()
        {
            yield return m_WrongFeedbacks.PlayFeedbacksCoroutine(m_WrongFeedbacks.transform.position);
        }

        public void ResetFeedbacks()
        {
            if (m_CorrectFeedbacks != null)
                m_CorrectFeedbacks.RestoreInitialValues();
            if (m_CorrectDisplayFeedbacks != null)
                m_CorrectDisplayFeedbacks.RestoreInitialValues();
            if (m_WrongFeedbacks != null)
                m_WrongFeedbacks.RestoreInitialValues();
        }

        public void Deactivate()
        {
            Disable();
            m_CanvasGroup.alpha = 0.25f;
            m_IsActive = false;
        }

        public void Activate()
        {
            m_CanvasGroup.alpha = 1f;
            m_IsActive = true;
            base.Enable();
        }

        public override void Enable()
        {
            if (!m_IsActive)
                Activate();
            else 
                base.Enable();
        }
    }
}
