using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace com.indibid.runner.UI
{
    [RequireComponent(typeof(Image))]
    public class UISpritesheetAnimator : MonoBehaviour
    {
        protected Image m_Image;

        [SerializeField]
        protected List<Sprite> m_SpriteArray;
        [SerializeField]
        protected int m_FPS = 30;
        [SerializeField]
        protected bool m_Loop = true;

        protected bool m_ShouldPlay;

        private int m_CurrentIndex;

        private void Awake()
        {
            m_Image = GetComponent<Image>();
        }
        private void Start()
        {
            // m_Image = GetComponent<Image>();
            // Func_PlayUIAnim();
        }
        private void OnEnable()
        {
            Func_PlayUIAnim();
        }

        public void Func_PlayUIAnim()
        {
            StartCoroutine(Func_PlayAnimUI());
        }

        IEnumerator Func_PlayAnimUI()
        {
            m_ShouldPlay = true;
            while (m_ShouldPlay)
            {
                m_Image.sprite = m_SpriteArray[m_CurrentIndex];
                yield return new WaitForSeconds(1f / m_FPS);
                m_CurrentIndex++;

                if (m_CurrentIndex == m_SpriteArray.Count)
                {
                    m_CurrentIndex = 0;
                    m_ShouldPlay = m_Loop;

                }
            }
        }
    }
}
