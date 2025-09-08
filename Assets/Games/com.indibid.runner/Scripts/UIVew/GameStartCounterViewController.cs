using System;
using com.indibid.runner.Core;
using com.indibid.runner.Events;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.UI;
namespace com.indibid.runner.UI
{

    public class GameStartCounterViewController : ViewController
    {
        public MMCountdown mMCountdown;
        public Text m_CounterText;
        private Action onCountDownFinishedCallback;

        private void OnEnable()
        {
            m_CounterText.text = mMCountdown.CountdownFrom.ToString();
            Debug.Log("GameStartCounterViewController opened____________" + mMCountdown.CurrentTime);
            // Close any unnecessary views before starting the countdown
            // UIManager.s_Instance.CloseViewController(UIConstants.k_RootViewController);
            // mMCountdown.ResetCountdown();
            GSEventHandler.RegisterEvent<Action>(GameEvents.k_OnShowCountDown, StartCountdown);
        }

        private void OnDisable()
        {
            mMCountdown.ResetCountdown();
            GSEventHandler.UnregisterEvent<Action>(GameEvents.k_OnShowCountDown, StartCountdown);
        }

        /// <summary>
        /// Starts the countdown and accepts an action to be called when the countdown finishes.
        /// </summary>
        /// <param name="onCountDownFinished">Callback to call when the countdown is finished.</param>
        public void StartCountdown(Action onCountDownFinished)
        {
            onCountDownFinishedCallback = null;
            Debug.Log("Counter Start____________" + mMCountdown.CurrentTime);
            mMCountdown.ResetCountdown();
            mMCountdown.StartCountdown();
            // Assign the callback passed in
            onCountDownFinishedCallback = onCountDownFinished;

            // Reset the countdown and start it
        }


        // Call back referenced from inspector
        public void OnCounterFinished()
        {
            // Notify that the counter has finished
            onCountDownFinishedCallback?.Invoke();
            Debug.Log("Counter finished____________" + mMCountdown.CurrentTime);
            UIManager.s_Instance.CloseViewController(UIConstants.k_GameStartCounterViewController);
        }
    }

}
