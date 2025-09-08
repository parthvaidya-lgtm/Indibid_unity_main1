using System;
using System.Linq;
using com.indibid.runner.Core;
using com.indibid.runner.Events;
using IndibidSdk.Runtime.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.indibid.runner.UI
{
    public class TimeUpScoreViewController : ViewController
    {
        public delegate void EmptyHandler();

        private string key = "EndScreen";

        // public TextMeshProUGUI m_DistanceText, m_TimeText, m_CoinsText, m_PowerUpText, m_NearMissText, m_JumpText,
        // m_CoinWithPowerUp;
        public TextMeshProUGUI m_Total;
        public TextMeshProUGUI m_Title;
        public TextMeshProUGUI m_CoinsText;
        public TextMeshProUGUI m_DistanceText;

        public GameObject m_RestartButtonObject, m_QuitButtonObject;
        private void Awake()
        {
        }

        private void OnEnable()
        {
            GSEventHandler.RegisterEvent<FallStateType>(GameEvents.k_OnGameEnd, OnGameEnd);

            string distance = ScoreManager.GetTotalDistanceTraveled().ToString();
            m_DistanceText.text = String.Concat(distance, "m");
            // m_TimeText.text = ScoreManager.GetTotalTimeInSeconds().ToString();
            m_CoinsText.text = ScoreManager.GetTotalCoinsCollected().ToString();
            // m_PowerUpText.text = ScoreManager.GetPowerUpCollected().ToString();
            // m_NearMissText.text = ScoreManager.GetTotalNearMisses().ToString();
            // // m_JumpText.text = ScoreManager.getota().ToString();
            // m_CoinWithPowerUp.text = ScoreManager.GetCoinsDuringPowerUp().ToString();
            m_Total.text = ScoreManager.CalculateScore().ToString("N0");

            switch (GameManager.s_Instance.GetGameDataModel().gameMode)
            {
                case GameMode.Practice:
                    m_RestartButtonObject.SetActive(true);
                    m_QuitButtonObject.SetActive(true);
                    break;
                case GameMode.Entry:
                    m_RestartButtonObject.SetActive(false);
                    m_QuitButtonObject.SetActive(true);
                    break;

            }
        }

        private void OnDisable()
        {
            GSEventHandler.UnregisterEvent<FallStateType>(GameEvents.k_OnGameEnd, OnGameEnd);
        }

        private void OnGameEnd(FallStateType gameEndType)
        {
            switch (gameEndType)
            {
                case FallStateType.FallDown:
                    m_Title.text = "Game Over";
                    break;
                case FallStateType.Tired:
                    m_Title.text = "Time's Up!";
                    break;
            }

        }

        public void GameQuit()
        {
            Debug.Log("Quit Initiated from Indibid runner ___________");
            //IBGameSessionQuitInfo iBGameSessionQuitInfo = new IBGameSessionQuitInfo();
            //iBGameSessionQuitInfo.Score = ScoreManager.CalculateScore();
            //IBSdkEvents.ExecuteEvent<IBGameSessionQuitInfo>(IBEvents.k_OnQuitButtonPressed, iBGameSessionQuitInfo);
        }
        public void Restart()
        {
            uiManager.CloseViewController(GetType().Name);
            ShowLoading();
            Time.timeScale = 1f;
        }

        private void ShowLoading()
        {
            // Open the LoadingViewController by string key
            var loadingVC = UIManager.s_Instance.GetViewController("LoadingViewController");

            if (loadingVC != null)
            {
                // Use reflection to access StartLoading method or cast as ViewController
                loadingVC.Open(); // You can call the Open method from ViewController

                // Invoke the loading process
                StartLoadingProcess(loadingVC);
            }
        }

        private void StartLoadingProcess(ViewController loadingVC)
        {
            // Check if the ViewController has the specific method we want to invoke
            var methodInfo = loadingVC.GetType().GetMethod("StartLoading");

            if (methodInfo != null)
            {
                // Define the callback for fade-in complete
                Action onFadeInComplete = () =>
                {
                    GameManager.s_Instance.Restart(() =>
                   {
                       TriggersFadeOut();
                   });
                    Debug.Log("Fade-in Complete! Now perform additional game actions.");
                    // Here you can decide when to call the fade-out
                };

                // Define the callback for fade-out complete
                Action onFadeOutComplete = () =>
                {
                    Debug.Log("Fade-out Complete!");
                };

                // Call StartLoading via reflection with parameters
                methodInfo.Invoke(loadingVC, new object[] { 1f, onFadeInComplete, onFadeOutComplete, true });
            }
        }

        private void TriggersFadeOut()
        {
            // Get the LoadingViewController as a ViewController
            var loadingVC = UIManager.s_Instance.GetViewController("LoadingViewController");

            if (loadingVC != null)
            {
                // Use reflection to access TriggerFadeOut method
                var methodInfo = loadingVC.GetType().GetMethod("TriggerFadeOut");

                if (methodInfo != null)
                {
                    // Call TriggerFadeOut via reflection
                    methodInfo.Invoke(loadingVC, null);
                }
            }
        }

    }
}
