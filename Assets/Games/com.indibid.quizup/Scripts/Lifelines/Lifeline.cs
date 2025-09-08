using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace com.indibid.quizup
{
    public interface ILifelineDelegate
    {
        public Question CurrentQuestion { get; }
        
        public Coroutine StartCoroutine(IEnumerator coroutine);
        public void StopCoroutine(Coroutine coroutine);
        
        public void PauseTimers(bool pauseGlobalTimer);
        public void ResumeAllTimers();
        public void DeactivateOptions(params string[] options);
        public void ToggleHint(bool show);
        public void OnLifelineUsed(string lifelineId);
        public void ChangeQuestion();
    }
    
    [Serializable]
    public abstract class Lifeline
    {
        [SerializeField] protected string m_Id;
        [SerializeField] protected string m_DisplayName; 
        [SerializeField] protected Sprite m_IconSprite;
        
        public ILifelineDelegate Delegate { get; set; }

        public string Id => m_Id;
        public string DisplayName => m_DisplayName;
        public Sprite IconSprite => m_IconSprite;
        
        public bool Used { get; set; }
        public bool Active { get; protected set; }

        public void UseLifeline()
        {
            if (Used)
                return;

            Active = true;
            UseLifelineInternal();
            Used = true;
            Delegate.OnLifelineUsed(m_Id);
        }

        protected abstract void UseLifelineInternal();

        public void CompleteLifelineUse()
        {
            CompleteLifelineUseInternal();
            Active = false;
        }

        protected virtual void CompleteLifelineUseInternal() { }

        public virtual void OnNewQuestion()
        {
            if (Active)
                CompleteLifelineUse();
        }

        public virtual void OnAwake() { }
        public virtual void OnEnable() { }
        public virtual void OnStart() { }
        public virtual void OnUpdate() { }
        public virtual void OnDisable() { }
        public virtual void OnDestroy() { }
    }
}
