using System;
using System.Collections;
using System.Collections.Generic;
using com.indibid.quizup.Shared.Events;
using UnityEngine;

namespace com.indibid.quizup
{
    public interface IUiManager : IQuizModule
    {
        public void RegisterView(UIViewController viewController);
        public UIViewController ShowView(string viewId, params string[] hideViews);
        public void HideView(string viewId);
        public UIPopupViewController ShowPopup(string popupId, UIPopupViewController popupPrefab);
        public bool HidePopup(UIPopupViewController popup);
    }
    
    [DefaultExecutionOrder(-9998)]
    public class UIManager : MonoBehaviour, IUiManager
    {
        private readonly Dictionary<string, UIViewController> m_ViewControllers = new Dictionary<string, UIViewController>();
        private readonly Dictionary<string, UIViewController> m_ActiveViewControllers = new Dictionary<string, UIViewController>();
        private readonly List<UIPopupViewController> m_ActivePopups = new List<UIPopupViewController>();
        
        private UIViewController RootViewController { get; set; }

        private void Awake()
        {
            QuizManager.RegisterManager<IUiManager>(this);
        }

        private void Start()
        {
            if (RootViewController != null)
            {
                StartCoroutine(ShowRoot_Co());
            }
        }

        private IEnumerator ShowRoot_Co()
        {
            yield return new WaitForSeconds(0.025f);
            ShowView(RootViewController.ViewID);
        }

        private void OnEnable()
        {
            GSEventHandler.RegisterEvent(EventIds.Quiz.k_OnQuestionBankLoaded, OnQuestionBankLoaded);
        }

        private void OnDisable()
        {
            GSEventHandler.UnregisterEvent(EventIds.Quiz.k_OnQuestionBankLoaded, OnQuestionBankLoaded);
        }

        private void OnQuestionBankLoaded()
        {
            Debug.Log($"{GetType().Name}: Question bank loading, beginning game");
        }

        public void RegisterView(UIViewController viewController)
        {
            var viewId = viewController.ViewID;
            
            if (!m_ViewControllers.TryAdd(viewId, viewController))
            {
                Debug.LogError($"{GetType().Name}: View controller with ID {viewId} already registered. Cannot register new view", viewController);
                return;
            }

            if (viewController.IsRoot)
                RootViewController = viewController;
        }

        public UIViewController ShowView(string viewId, params string[] hideViews)
        {
            if (m_ViewControllers.TryGetValue(viewId, out var viewController))
            {
                viewController.Show();
                m_ActiveViewControllers.TryAdd(viewId, viewController);
            }

            if (hideViews.Length > 0)
            {
                foreach (var id in hideViews)
                {
                    if (m_ActiveViewControllers.TryGetValue(id, out var hideView))
                    {
                        hideView.Hide();
                        m_ActiveViewControllers.Remove(id);
                    }
                }
            }

            return viewController;
        }

        public UIPopupViewController ShowPopup(string popupId, UIPopupViewController popupPrefab)
        {
            UIPopupViewController popup = null;
            if (!m_ViewControllers.TryGetValue(popupId, out var viewController))
                popup = Instantiate(popupPrefab, transform);
            else
            {
                popup = viewController as UIPopupViewController;
            }

            if (popup != null)
            {
                popup.Show();
                m_ActivePopups.Add(popup);
            }
            
            return popup;
        }

        public bool HidePopup(UIPopupViewController popup)
        {
            popup.Hide();
            return m_ActivePopups.Remove(popup);
        }

        public void HideView(string viewId)
        {
            if (m_ViewControllers.TryGetValue(viewId, out var viewController))
                viewController.Hide();
        }

        private void OnDestroy()
        {
            m_ActivePopups.Clear();
            m_ActiveViewControllers.Clear();
            m_ViewControllers.Clear();
            RootViewController = null;
        }
    }
}
