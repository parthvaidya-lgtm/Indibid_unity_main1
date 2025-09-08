using System;
using System.Collections;
using System.Collections.Generic;
using com.indibid.quizup.Shared.Events;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace com.indibid.quizup
{
    public class StreakBarView : MonoBehaviour
    {
        [MMFInspectorButton(nameof(DebugBumpBar))] public bool m_DebugBumpButton;
        
        [SerializeField] private MMProgressBar m_ProgressBar;
        [SerializeField] private TextMeshProUGUI m_StreakLabel;
        [SerializeField] private Image m_StreakIcon;

        [SerializeField] private bool m_RunTimer;
        [SerializeField] private float m_BarCooldownSpeed = 0.05f;
        [SerializeField] private float m_BumpAmount = 0.3f;

        [Range(0f, 15f)] [SerializeField] private float m_CooldownOnStreakIncrease = 0.5f;
        [Range(0f, 15f)] [SerializeField] private float m_CooldownOnProgressIncrease = 0.5f;
        
        [Header("Feedbacks")]
        [SerializeField] private MMF_Player m_ActivateStreakFeedbacks;
        [SerializeField] private MMF_Player m_UpdateStreakFeedbacks;
        [SerializeField] private MMF_Player m_DeactivateStreakFeedbacks;

        private int m_CurrentStreakMultiplier = 1;

        public List<float> m_StreakThresholds = new List<float>();

        private Coroutine m_StreakCooldownCoroutine;
        private bool m_IsPaused;
        private bool m_AllowCooldown = true;

        //added by parth
        private int m_CumulativeStreak = 0;  
        public int CurrentStreak => m_CumulativeStreak; 

        private void Awake()
        {
            m_ProgressBar.OnBarMovementIncreasingStop.AddListener(OnIncreaseStop);
            ResetStreak();
        }

        private void DebugBumpBar()
        {
            BumpBar(m_BumpAmount);
        }

        private void OnIncreaseStop()
        {
            float cooldown = UpdateStreak() ? m_CooldownOnStreakIncrease : m_CooldownOnProgressIncrease;
            if (m_StreakCooldownCoroutine != null)
            {
                StopCoroutine(m_StreakCooldownCoroutine);
            }
            
            m_StreakCooldownCoroutine = StartCoroutine(StreakCooldown_Co(cooldown));
        }

        /// <summary>
        /// Coroutine to wait for a bit after a streak increase before beginning to run down progress again
        /// </summary>
        /// <returns></returns>
        private IEnumerator StreakCooldown_Co(float cooldown)
        {
            float elapsedTime = 0f;
            while (elapsedTime < cooldown && m_AllowCooldown)
            {
                if (!m_IsPaused)
                    elapsedTime = Mathf.Min(elapsedTime + Time.deltaTime, cooldown);
                yield return null;
            }
            
            ResumeTimer();
            m_AllowCooldown = true;
            m_StreakCooldownCoroutine = null;
        }

        private bool UpdateStreak()
        {
            var progress = m_ProgressBar.BarProgress;
            var lastIndex = m_StreakThresholds.Count - 1;
            var cachedMultiplier = m_CurrentStreakMultiplier;

            bool streakUpdated = false;

            // Iterate through thresholds to check both increase and decrease in streak
            for (int i = 0; i <= lastIndex; i++)
            {
                var multiplier = i + 2;

                if (i == lastIndex && progress >= m_StreakThresholds[i]) // Handle max streak case
                {
                    if (m_CurrentStreakMultiplier != multiplier)
                    {
                        m_CurrentStreakMultiplier = multiplier;
                        streakUpdated = true;
                    }
                }
                else if (progress >= m_StreakThresholds[i] && progress < m_StreakThresholds[i + 1]) // General case
                {
                    if (m_CurrentStreakMultiplier != multiplier)
                    {
                        m_CurrentStreakMultiplier = multiplier;
                        streakUpdated = true;
                    }

                    break; // Exit loop once the correct multiplier is found
                }
                else if (progress < m_StreakThresholds[0] && m_CurrentStreakMultiplier != 1) // Handle case when progress is below the first threshold
                {
                    m_CurrentStreakMultiplier = 1;
                    streakUpdated = true;
                }
            }

            if (streakUpdated)
            {
                if (m_CurrentStreakMultiplier > cachedMultiplier)
                {
                    m_CumulativeStreak++;   // bump cumulative only on increase
                }

                UpdateStreakUI(m_CurrentStreakMultiplier);
                GSEventHandler.ExecuteEvent(EventIds.Quiz.k_OnStreakUpdate, m_CurrentStreakMultiplier);
            }

            return cachedMultiplier < m_CurrentStreakMultiplier;
        }

        private void OnEmpty()
        {
            Debug.Log("Bar is empty");
            PauseTimer();
        }

        private bool IsFull()
        {
            return m_ProgressBar.BarProgress >= 1f;
        }

        private void Update()
        {
            if (m_RunTimer && !m_IsPaused)
            {
                var targetProgress = m_ProgressBar.BarProgress - (Time.deltaTime * m_BarCooldownSpeed);
                m_ProgressBar.SetBar01(targetProgress);
                UpdateStreak();
                if (targetProgress <= 0f)
                    OnEmpty();
            }
        }

        public void PauseAllTimers()
        {
            m_IsPaused = true;
        }

        public void RunAllTimers()
        {
            m_IsPaused = false;
        }

        private void PauseTimer()
        {
            m_RunTimer = false;
        }

        private void ResumeTimer()
        {
            m_RunTimer = true;
        }

        private void ResetStreak(bool playFeedbacks = false)
        {
            m_CurrentStreakMultiplier = 1;
            m_CumulativeStreak = 0; // reset cumulative added by parth
            m_StreakLabel.text = string.Empty;
            DeactivateStreakIcon();
        }

        private void UpdateStreakUI(int multiplier)
        {
            if (multiplier <= 1)
            {

                ResetStreak();
            }
            else
            {
                m_StreakLabel.text = $"{multiplier}x";
                ActivateStreakIcon();

                //add streak value parth
               
            }
        }

        private void DeactivateStreakIcon()
        {
            m_StreakIcon.gameObject.SetActive(false);
        }

        private void ActivateStreakIcon()
        {
            m_StreakIcon.gameObject.SetActive(true);
        }

        public void UpdateBar(float timeBonus)
        {
            if (timeBonus <= 0f)
                return;
            
            float bumpAmount = timeBonus * m_BumpAmount;
            BumpBar(bumpAmount);
        }

        public void DropCooldown()
        {
            if (m_StreakCooldownCoroutine != null)
                m_AllowCooldown = false;
        }

        private void BumpBar(float bumpAmount)
        {
            PauseTimer();
            var targetProgress = Mathf.Clamp(m_ProgressBar.BarProgress + bumpAmount, 0f, 1f);
            m_ProgressBar.UpdateBar01(targetProgress);
        }

        public void ResetBar()
        {
            ResetStreak();
            m_ProgressBar.SetBar01(0f);
            GSEventHandler.ExecuteEvent(EventIds.Quiz.k_OnStreakUpdate, m_CurrentStreakMultiplier);
        }
    }
}
