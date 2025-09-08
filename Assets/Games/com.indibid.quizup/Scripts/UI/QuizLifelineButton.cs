using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.indibid.quizup
{
    public class QuizLifelineButton : UIButton
    {
        [SerializeField] private string m_LifelineId;
        [SerializeField] private CanvasGroup m_CanvasGroup;
        [SerializeField] private TextMeshProUGUI m_LifelineNameLabel;
        [SerializeField] private Image m_LifelineIcon;

        public string LifelineId => m_LifelineId;
        public Lifeline Lifeline { get; private set; }

        protected override void OnClickedInternal()
        {
            Lifeline.UseLifeline();
            Deactivate();
            m_ClickFeedbacks.PlayFeedbacks();
        }

        public void SetData(Lifeline lifeline)
        {
            Lifeline = lifeline;
            m_LifelineNameLabel.text = lifeline.DisplayName;
            m_LifelineIcon.sprite = lifeline.IconSprite;
        }

        public void Deactivate()
        {
            m_CanvasGroup.alpha = 0.3f;
            Disable();
        }

        public void Activate()
        {
            m_CanvasGroup.alpha = 1f;
            Enable();
        }

        public override void ResetButton()
        {
            base.ResetButton();
            Activate();
        }
    }
}
