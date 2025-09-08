
using System;
using com.indibid.runner.Core;
using IndibidSdk.Runtime.Events;
using TMPro;
using UnityEngine;
namespace com.indibid.runner.UI
{
    public class GameEndViewController : ViewController
    {
        public delegate void EmptyHandler();

        private string key = "EndScreen";

        public TextMeshProUGUI m_DistanceText, m_TimeText, m_CoinsText, m_PowerUpText, m_NearMissText, m_JumpText,
        m_CoinWithPowerUp, m_Total;

        public GameObject m_RestartButtonObject, m_QuitButtonObject;
        private void Awake()
        {
        }

        private void OnEnable()
        {
            m_DistanceText.text = ScoreManager.GetTotalDistanceTraveled().ToString();
            m_TimeText.text = ScoreManager.GetTotalTimeInSeconds().ToString();
            m_CoinsText.text = ScoreManager.GetTotalCoinsCollected().ToString();
            m_PowerUpText.text = ScoreManager.GetPowerUpCollected().ToString();
            m_NearMissText.text = ScoreManager.GetTotalNearMisses().ToString();
            // m_JumpText.text = ScoreManager.getota().ToString();
            m_CoinWithPowerUp.text = ScoreManager.GetCoinsDuringPowerUp().ToString();
            m_Total.text = ScoreManager.CalculateScore().ToString();

            switch (GameManager.s_Instance.GetGameDataModel().gameMode)
            {
                case GameMode.Practice:
                    m_RestartButtonObject.SetActive(true);
                    m_QuitButtonObject.SetActive(false);
                    break;
                case GameMode.Entry:
                    m_RestartButtonObject.SetActive(false);
                    m_QuitButtonObject.SetActive(true);
                    break;

            }
        }


        public void GameQuit()
        {
            Debug.Log("Quit Initiated from Indibid runner ___________");
            IBGameSessionQuitInfo iBGameSessionQuitInfo = new IBGameSessionQuitInfo();
            iBGameSessionQuitInfo.Score = ScoreManager.CalculateScore();
            IBSdkEvents.ExecuteEvent<IBGameSessionQuitInfo>(IBEvents.k_OnQuitButtonPressed, iBGameSessionQuitInfo);
        }
        public void Restart()
        {
            uiManager.CloseViewController(GetType().Name);
            GameManager.s_Instance.ShowLoading(OnFadeInCompleteAtReStart, OnFadeOutCompleteAtReStart);
            Time.timeScale = 1f;
        }

        public void OnFadeInCompleteAtReStart()
        {
            GameManager.s_Instance.Restart(() =>
                {
                    TriggersFadeOut();
                });
            Debug.Log("Fade-in Complete! Now perform additional game actions.");
            // Here you can decide when to call the fade-out
        }

        public void OnFadeOutCompleteAtReStart()
        {
            Debug.Log("Fade-out Complete!");
        }

        // private void ShowLoading()
        // {
        //     // Open the LoadingViewController by string key
        //     var loadingVC = UIManager.s_Instance.GetViewController("LoadingViewController");

        //     if (loadingVC != null)
        //     {
        //         // Use reflection to access StartLoading method or cast as ViewController
        //         loadingVC.Open(); // You can call the Open method from ViewController

        //         // Invoke the loading process
        //         StartLoadingProcess(loadingVC);
        //     }
        // }

        // private void StartLoadingProcess(ViewController loadingVC)
        // {
        //     // Check if the ViewController has the specific method we want to invoke
        //     var methodInfo = loadingVC.GetType().GetMethod("StartLoading");

        //     if (methodInfo != null)
        //     {
        //         // Define the callback for fade-in complete
        //         Action onFadeInComplete = () =>
        //         {
        //             GameManager.s_Instance.Restart(() =>
        //            {
        //                TriggersFadeOut();
        //            });
        //             Debug.Log("Fade-in Complete! Now perform additional game actions.");
        //             // Here you can decide when to call the fade-out
        //         };

        //         // Define the callback for fade-out complete
        //         Action onFadeOutComplete = () =>
        //         {
        //             Debug.Log("Fade-out Complete!");
        //         };

        //         // Call StartLoading via reflection with parameters
        //         methodInfo.Invoke(loadingVC, new object[] { 1f, onFadeInComplete, onFadeOutComplete, true });
        //     }
        // }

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
