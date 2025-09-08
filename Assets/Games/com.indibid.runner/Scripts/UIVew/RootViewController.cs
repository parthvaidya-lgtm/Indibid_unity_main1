using System;
using System.Collections.Generic;
using System.Linq;
using com.indibid.runner.Events;
using com.indibid.runner.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static com.indibid.runner.Types;
using MoreMountains.Tools;
using System.Collections;

namespace com.indibid.runner.UI
{
    public class RootViewController : ViewController
    {
        [SerializeField] private TextMeshProUGUI m_ScoreText;
        [SerializeField] private TextMeshProUGUI m_CoinText;
        [SerializeField] private GameObject m_PowerUpObject, m_TimerObject, m_InfinityObject;
        [SerializeField] private Transform m_PowerUpParent;
        [SerializeField] private Sprite[] m_powerUpIcon;
        public MMCountdown mMCountdown;

        private Dictionary<PickupType, GameObject> activePowerUps = new Dictionary<PickupType, GameObject>();
        private Dictionary<PickupType, float> powerUpRemainingDurations = new Dictionary<PickupType, float>();
        private Dictionary<PickupType, float> powerUpInitialDurations = new Dictionary<PickupType, float>();
        private Dictionary<PickupType, Slider> powerUpSliders = new Dictionary<PickupType, Slider>();
        private Dictionary<PickupType, Coroutine> activeCoroutines = new Dictionary<PickupType, Coroutine>();

        private void Start()
        {
            mMCountdown.CountdownFrom = GameManager.s_Instance.GetCurrentDifficultySettings().m_GameTimeInSeconds;
        }

        private void OnEnable()
        {
            RegisterEvents();
        }

        private void OnDisable()
        {
            UnregisterEvents();
        }

        private void RegisterEvents()
        {
            GSEventHandler.RegisterEvent(GameEvents.k_OnCoinCollected, OnCoinCollected);
            GSEventHandler.RegisterEvent<float>(GameEvents.k_OnDistanceTravelled, OnDistanceTravelled);
            GSEventHandler.RegisterEvent<PickupType, float, bool>(GameEvents.k_OnPowerUpUIUpdate, OnPowerUIUpdate);
            GSEventHandler.RegisterEvent<PickupType>(GameEvents.k_OnPowerUpRanout, OnPowerUpRanout);
            GSEventHandler.RegisterEvent<TimeSpan>(GameEvents.k_OnTimerUpdated, UpdateTimer);
            GSEventHandler.RegisterEvent(GameEvents.k_OnGameRestart, ResetScore);
            GSEventHandler.RegisterEvent(GameEvents.k_OnCountDownFinished, OnCountDownFinished);
            GSEventHandler.RegisterEvent(GameEvents.k_OnGameTimerStop, OnCounterStop);
            GSEventHandler.RegisterEvent<PickupType>(GameEvents.k_OnPowerUpCollected, OnPowerUpCollected);
        }

        private void UnregisterEvents()
        {
            GSEventHandler.UnregisterEvent(GameEvents.k_OnCoinCollected, OnCoinCollected);
            GSEventHandler.UnregisterEvent<float>(GameEvents.k_OnDistanceTravelled, OnDistanceTravelled);
            GSEventHandler.UnregisterEvent<PickupType, float, bool>(GameEvents.k_OnPowerUpUIUpdate, OnPowerUIUpdate);
            GSEventHandler.UnregisterEvent<PickupType>(GameEvents.k_OnPowerUpRanout, OnPowerUpRanout);
            GSEventHandler.UnregisterEvent<TimeSpan>(GameEvents.k_OnTimerUpdated, UpdateTimer);
            GSEventHandler.UnregisterEvent(GameEvents.k_OnGameRestart, ResetScore);
            GSEventHandler.UnregisterEvent(GameEvents.k_OnCountDownFinished, OnCountDownFinished);
            GSEventHandler.UnregisterEvent(GameEvents.k_OnGameTimerStop, OnCounterStop);
            GSEventHandler.UnregisterEvent<PickupType>(GameEvents.k_OnPowerUpCollected, OnPowerUpCollected);
        }

        private void OnPowerUpCollected(PickupType type)
        {
            if (type == PickupType.TimeUp)
            {
                OnTimeAdded(5);
            }
        }

        private void ResetScore()
        {
            m_ScoreText.text = "0";
            m_CoinText.text = "0";
            mMCountdown.AutoStart = false;
            mMCountdown.ResetCountdown();
        }

        private void OnCountDownFinished()
        {
            switch (GameManager.s_Instance.GetGameDataModel().gameMode)
            {
                case GameMode.Practice:
                    m_TimerObject.SetActive(false);
                    m_InfinityObject.SetActive(true);

                    break;
                case GameMode.Entry:
                    m_TimerObject.SetActive(true);
                    m_InfinityObject.SetActive(false);
                    mMCountdown.StartCountdown();
                    break;
            }
        }

        private void OnCounterStop()
        {
            mMCountdown.StopCountdown();
        }

        public void OnPowerUIUpdate(PickupType type, float duration, bool isOn)
        {
            if (isOn)
            {
                GameObject powerUpInstance;
                Slider powerUpSlider;

                if (!activePowerUps.TryGetValue(type, out powerUpInstance))
                {
                    // Create or reuse inactive power-up UI object
                    powerUpInstance = InstantiateOrRecyclePowerUpObject(type);
                }

                // Initialize or reset the slider
                powerUpSlider = powerUpSliders[type];
                StartOrResetSmoothSlider(powerUpSlider, duration, type);
            }
            else
            {
                DeactivateAllPowerUps();
            }
        }

        private GameObject InstantiateOrRecyclePowerUpObject(PickupType type)
        {
            GameObject powerUpInstance = null;

            foreach (Transform child in m_PowerUpParent)
            {
                if (!child.gameObject.activeSelf)
                {
                    powerUpInstance = child.gameObject;
                    break;
                }
            }

            if (powerUpInstance == null)
            {
                powerUpInstance = Instantiate(m_PowerUpObject, m_PowerUpParent);
            }

            activePowerUps[type] = powerUpInstance;
            powerUpInstance.name = type.ToString();
            powerUpInstance.SetActive(true);

            Slider powerUpSlider = powerUpInstance.GetComponentInChildren<Slider>();
            powerUpSliders[type] = powerUpSlider;

            Image powerUpImage = powerUpInstance.transform.GetChild(0).GetChild(1).GetComponent<Image>();
            powerUpImage.sprite = m_powerUpIcon[(int)type];

            return powerUpInstance;
        }

        private void StartOrResetSmoothSlider(Slider slider, float duration, PickupType type)
        {
            StopActiveCoroutine(type);

            powerUpRemainingDurations[type] = duration;
            Coroutine newCoroutine = StartCoroutine(SmoothSliderCoroutine(slider, duration, type));
            activeCoroutines[type] = newCoroutine;
        }

        private void StopActiveCoroutine(PickupType type)
        {
            if (activeCoroutines.TryGetValue(type, out Coroutine runningCoroutine))
            {
                StopCoroutine(runningCoroutine);
                activeCoroutines.Remove(type);
            }
        }

        private IEnumerator SmoothSliderCoroutine(Slider slider, float duration, PickupType type)
        {
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                // If duration is updated during the coroutine, extend the time
                float updatedDuration = powerUpRemainingDurations[type];
                if (updatedDuration > duration)
                {
                    duration = updatedDuration;
                }

                elapsedTime += Time.deltaTime;
                slider.value = Mathf.Lerp(1f, 0f, elapsedTime / duration);
                yield return null;
            }

            slider.value = 0f;

            // // Ensure power-up deactivates if the timer is truly expired
            // if (powerUpRemainingDurations[type] <= 0)
            // {
            //     OnPowerUpRanout(type);
            // }
        }

        private void OnPowerUpRanout(PickupType type)
        {
            if (activePowerUps.TryGetValue(type, out GameObject powerUpInstance))
            {
                powerUpInstance.SetActive(false);
                activePowerUps.Remove(type);
                StopActiveCoroutine(type);
                powerUpRemainingDurations.Remove(type);
                powerUpSliders.Remove(type);
                activeCoroutines.Remove(type);
            }
        }

        private void DeactivateAllPowerUps()
        {
            foreach (var powerUp in activePowerUps.Values)
            {
                powerUp.SetActive(false);
            }

            activePowerUps.Clear();
            powerUpRemainingDurations.Clear();
            powerUpSliders.Clear();
            activeCoroutines.Clear();
        }

        // private void StartSmoothSlider(Slider slider, float duration, float targetValue)
        // {
        //     // Use a unique coroutine for each slider
        //     StartCoroutine(MoveSliderSmoothly(slider, targetValue, duration));
        // }

        // private IEnumerator MoveSliderSmoothly(Slider slider, float target, float time)
        // {
        //     float elapsedTime = 0f;
        //     float startValue = slider.value;

        //     while (elapsedTime < time)
        //     {
        //         elapsedTime += Time.deltaTime;
        //         slider.value = Mathf.Lerp(startValue, target, elapsedTime / time);
        //         yield return null;
        //     }

        //     slider.value = target; // Ensure it ends at the exact target value
        // }

        // private void OnPowerUpRanout(PickupType type)
        // {
        //     if (activePowerUps.TryGetValue(type, out GameObject powerUpInstance))
        //     {
        //         powerUpInstance.SetActive(false);
        //         activePowerUps.Remove(type);
        //         powerUpRemainingDurations.Remove(type);
        //         powerUpInitialDurations.Remove(type);
        //         powerUpSliders.Remove(type);
        //     }
        // }

        // private void OnPowerUpRanout(PickupType type)
        // {
        //     if (activePowerUps.TryGetValue(type, out GameObject powerUpInstance))
        //     {
        //         powerUpInstance.SetActive(false);
        //         activePowerUps.Remove(type);
        //         powerUpRemainingDurations.Remove(type);
        //         powerUpInitialDurations.Remove(type);
        //         powerUpSliders.Remove(type);
        //     }
        // }

        // private void Update()
        // {
        //     List<PickupType> expiredPowerUps = new List<PickupType>();

        //     foreach (var type in powerUpRemainingDurations.Keys.ToList())
        //     {
        //         float remainingDuration = powerUpRemainingDurations[type];
        //         remainingDuration -= Time.deltaTime;
        //         powerUpRemainingDurations[type] = remainingDuration;

        //         if (remainingDuration <= 0)
        //         {
        //             expiredPowerUps.Add(type);
        //             continue;
        //         }

        //         if (powerUpSliders.TryGetValue(type, out Slider slider))
        //         {
        //             float initialDuration = powerUpInitialDurations[type];
        //             float targetValue = remainingDuration / initialDuration;

        //             // Smoothly transition the slider value towards the target
        //             slider.value = Mathf.Lerp(slider.value, targetValue, Time.deltaTime * 5f);
        //         }
        //     }

        //     foreach (var expiredType in expiredPowerUps)
        //     {
        //         OnPowerUpRanout(expiredType);
        //     }

        //     if (Input.GetKeyDown(KeyCode.V))
        //     {
        //         OnTimeAdded(5);
        //     }
        // }

        private void OnDistanceTravelled(float distance)
        {
            m_ScoreText.text = ScoreManager.CalculateCurrentScore().ToString("N0");
        }

        private void UpdateTimer(TimeSpan time)
        {
            // Update timer logic if needed
        }

        public void OnTimeAdded(int time)
        {
            mMCountdown.CurrentTime += time;
        }

        public void OnTimerFinished()
        {
            GSEventHandler.ExecuteEvent(GameEvents.k_OnGameTimerFinished);
        }

        private void OnCoinCollected()
        {
            m_CoinText.text = ScoreManager.GetCurrentCoinsCollected().ToString();
        }

        public void GamePause()
        {
            GameManager.s_Instance.GamePause();
        }
    }
}
