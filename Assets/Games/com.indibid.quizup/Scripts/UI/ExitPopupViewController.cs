using System.Collections;
using System.Collections.Generic;
using IndibidSdk.Runtime.Events;
using UnityEngine;
using UnityEngine.UI;

using static com.indibid.quizup.QuizManager;

namespace com.indibid.quizup
{
    public class ExitPopupViewController : UIPopupViewController
    {
        public override string ViewID => nameof(ExitPopupViewController);
        
        [SerializeField] private Button m_YesButton;
        [SerializeField] private Button m_NoButton;

        protected override void Awake()
        {
            base.Awake();
            m_YesButton.onClick.AddListener(OnExitConfirmed);
            m_NoButton.onClick.AddListener(OnExitCancelled);
        }

        private void OnExitConfirmed()
        {
            IBSdkEvents.ExecuteEvent(IBEvents.k_OnQuitButtonPressed, new IBGameSessionQuitInfo()
            {
                Score = 0f
            });
        }

        private void OnExitCancelled()
        {
            UI.HidePopup(this);
        }
    }
}
