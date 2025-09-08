using MoreMountains.Feedbacks;
using UnityEngine.UI;
using UnityEngine;

namespace com.indibid.quizup
{
    public class UIButton : MonoBehaviour
    {
        [SerializeField] protected MMF_Player m_ClickFeedbacks;
        
        protected Button m_Button;
        
        public bool Interactable { get; protected set; }
        
        private void Awake()
        {
            m_Button = GetComponent<Button>();
            m_Button.onClick.AddListener(OnClicked);
        }

        public void OnClicked()
        {
            if (!Interactable)
                return;
            OnClickedInternal();
        }

        protected virtual void OnClickedInternal()
        {
            
        }
        
        public virtual void Disable()
        {
            Interactable = false;
        }

        public virtual void Enable()
        {
            Interactable = true;
        }

        public virtual void ResetButton()
        {
            Enable();
        }
    }
}