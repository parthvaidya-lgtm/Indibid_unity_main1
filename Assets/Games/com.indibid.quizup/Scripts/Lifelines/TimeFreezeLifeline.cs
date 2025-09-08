using System;
using System.Collections;
using UnityEngine;

namespace com.indibid.quizup
{
    [Serializable]
    public class TimeFreezeLifeline : Lifeline
    {
        [Range(1f, 10f)]
        [SerializeField] private float m_FreezeDuration = 1f;

        private Coroutine m_TimeFreezeCoroutine;
        
        protected override void UseLifelineInternal()
        {
            Delegate.PauseTimers(true);
            m_TimeFreezeCoroutine = Delegate.StartCoroutine(FreezeTime_Co());
        }

        public override void OnNewQuestion()
        {
            if (m_TimeFreezeCoroutine != null)
                Delegate.StopCoroutine(m_TimeFreezeCoroutine);
            base.OnNewQuestion();
        }

        private IEnumerator FreezeTime_Co()
        {
            yield return new WaitForSeconds(m_FreezeDuration);
            Delegate.ResumeAllTimers();
            m_TimeFreezeCoroutine = null;
        }
    }
}