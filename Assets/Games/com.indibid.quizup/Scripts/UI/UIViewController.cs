using System;
using System.Collections;
using System.Collections.Generic;
using com.indibid.quizup.Shared.Events;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace com.indibid.quizup
{
    public abstract class UIViewController : MonoBehaviour
    {
        [MMFInspectorButton(nameof(Show))] public bool m_ShowButton;
        [MMFInspectorButton(nameof(Hide))] public bool m_HideButton;
        
        public abstract string ViewID { get; }
        public virtual bool IsRoot => false;
        public virtual bool IsPopup => false;
        
        [SerializeField] protected MMF_Player m_ShowFeedbacks;
        [SerializeField] protected MMF_Player m_HideFeedbacks;

        protected virtual void Awake()
        {
            Initialize();
            OnAwake();
        }
        
        public void Initialize()
        {
            RegisterSelf();
            
            if (m_ShowFeedbacks != null)
                m_ShowFeedbacks.Events.OnComplete.AddListener(OnViewDidShow);
            if (m_HideFeedbacks != null)
                m_HideFeedbacks.Events.OnComplete.AddListener(OnViewDidHide);
        }

        protected virtual void RegisterSelf()
        {
            try
            {
                QuizManager.UI.RegisterView(this);
            }
            catch (NullReferenceException nullEx)
            {
                Debug.LogWarning($"Could not register {GetType().Name} with UI manager");
            }
            catch (Exception e)
            {
                Debug.LogError($"{GetType().Name}: Unexpected exception when registering view controller -- {e.ToString()}");
            }
        }

        protected virtual void OnEnable()
        {
            OnOnEnable();
        }

        protected virtual void OnDisable()
        {
            OnOnDisable();
        }

        protected virtual void Start()
        {
            if (!IsRoot)
                gameObject.SetActive(false);
            OnStart();
        }
        
        protected virtual void OnAwake() { }
        
        protected virtual void OnOnEnable() { }
        
        protected virtual void OnOnDisable() { }
        
        protected virtual void OnStart() { }

        public void Show()
        {
            OnViewWillShow();
            PlayShowHideFeedbacks(true);
        }

        public void Hide()
        {
            OnViewWillHide();
            PlayShowHideFeedbacks(false);
        }

        protected void PlayShowHideFeedbacks(bool isShowing)
        {
            var stopFeedbacks = isShowing ? m_HideFeedbacks : m_ShowFeedbacks;
            var playFeedbacks = isShowing ? m_ShowFeedbacks : m_HideFeedbacks;
            
            if (stopFeedbacks != null && stopFeedbacks.IsPlaying && stopFeedbacks != playFeedbacks)
                stopFeedbacks.StopFeedbacks();
            
            if (playFeedbacks != null)
            {
                playFeedbacks.PlayFeedbacks();
            }
            else
            {
                if (isShowing)
                    OnViewDidShow();
                else
                    OnViewDidHide();
            }
        }

        protected virtual void OnViewWillShow()
        {
            GSEventHandler.ExecuteEvent<string>(EventIds.UI.k_OnViewWillShow, ViewID);
            gameObject.SetActive(true);
        }

        protected virtual void OnViewDidShow()
        {
            GSEventHandler.ExecuteEvent<string>(EventIds.UI.k_OnViewDidShow, ViewID);
        }

        protected virtual void OnViewWillHide()
        {
            GSEventHandler.ExecuteEvent<string>(EventIds.UI.k_OnViewWillHide, ViewID);
        }
        
        protected virtual void OnViewDidHide()
        {
            gameObject.SetActive(false);
            GSEventHandler.ExecuteEvent<string>(EventIds.UI.k_OnViewDidHide, ViewID);
        }
    }
}
