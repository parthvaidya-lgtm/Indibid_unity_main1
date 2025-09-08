using UnityEngine;
using MoreMountains.Tools;
using System;
using UnityEngine.UI;
using com.indibid.runner.Core;

namespace com.indibid.runner.UI
{
    public class LoadingViewController : ViewController
    {
        [SerializeField]
        private MMFader mMFader;

        [SerializeField]
        private Text loadingText;

        private float fadeDuration = 1f;
        private string baseLoadingText = "";
        private bool isAnimating = false;
        private Action onFadeInCompleteCallback;
        private Action onFadeOutCompleteCallback;
        private int dotCount = 0;
        private float animationInterval = 0.5f;

        public Slider m_LoadingSlider;
        public Text m_ProgressText, m_timer;
        public void StartLoading(float fadeDuration, Action fadeInComplete, Action fadeOutComplete, bool isFadeInEnable = true)
        {
            StartLoadingTextAnimation();
            this.fadeDuration = fadeDuration;
            this.onFadeInCompleteCallback = fadeInComplete;
            this.onFadeOutCompleteCallback = fadeOutComplete;
            if (isFadeInEnable)
            {
                StartFadeIn();
            }
            else
            {
                onFadeInCompleteCallback?.Invoke();
            }
        }

        private void OnDisable()
        {
            m_ProgressText.text = "00%";
        }

        public void TriggerFadeOut()
        {
            StartFadeOut();
        }

        private void StartFadeIn()
        {
            mMFader.FadeIn(fadeDuration, new MMTweenType(MMTween.MMTweenCurve.EaseInCubic));
            Invoke(nameof(OnFadeInComplete), fadeDuration);
        }

        private void OnFadeInComplete()
        {
            onFadeInCompleteCallback?.Invoke();
        }

        private void StartFadeOut()
        {
            mMFader.FadeOut(fadeDuration, new MMTweenType(MMTween.MMTweenCurve.EaseInCubic));
            Invoke(nameof(OnFadeOutComplete), fadeDuration);
        }

        private void OnFadeOutComplete()
        {
            StopLoadingTextAnimation();
            onFadeOutCompleteCallback?.Invoke();
            uiManager.CloseViewController(GetType().Name);
        }

        private void StartLoadingTextAnimation()
        {
            isAnimating = true;
            dotCount = 0;
            InvokeRepeating(nameof(AnimateLoadingText), 0f, animationInterval);
        }

        private void StopLoadingTextAnimation()
        {
            isAnimating = false;
            CancelInvoke(nameof(AnimateLoadingText));
            loadingText.text = baseLoadingText;
        }

        private void AnimateLoadingText()
        {
            if (!isAnimating) return;

            loadingText.text = baseLoadingText + new string('.', dotCount);
            dotCount = (dotCount + 1) % 4;
        }

        public void FillLoader(float progress, string progressText, string timer)
        {
            m_LoadingSlider.value = progress;
            m_ProgressText.text = progressText;
            m_timer.text = timer;
        }
    }
}
