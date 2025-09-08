using System;
using System.Collections;
using System.Collections.Generic;
using com.indibid.runner.Events;
using UnityEngine;
using static com.indibid.runner.Types;
using TMPro;
using MoreMountains.Feedbacks;
namespace com.indibid.runner
{
    public class PowerUpTextEffect : MonoBehaviour
    {
        private enum MovingState
        {
            Moving = 0,
            Stopped = 1,
        }
        private float moveSpeed = 300; // Speed of the movement
        private float lifeTime = 0.4f;  // Time before the text disappears
        public TextMeshProUGUI m_TimeText;
        private RectTransform rectTransform;
        [SerializeField] private MMF_Player m_FeedBackPlayer;

        public Color m_TextColor;


        MovingState m_State = MovingState.Stopped;
        private Vector2 m_InitialAnchorPosition;

        void OnEnable()
        {
            GSEventHandler.RegisterEvent<PickupType>(GameEvents.k_OnPowerUpCollected, StartMovement);
        }
        void OnDisable()
        {
            GSEventHandler.UnregisterEvent<PickupType>(GameEvents.k_OnPowerUpCollected, StartMovement);
        }
        private void Start()
        {
            // Get the RectTransform component
            rectTransform = GetComponent<RectTransform>();
            m_InitialAnchorPosition = rectTransform.anchoredPosition;
            SetTransparent();
        }
        private void StartMovement(PickupType pickup)
        {
            if (pickup == PickupType.TimeUp)
            {
                m_State = MovingState.Moving;
                m_FeedBackPlayer.PlayFeedbacks();
                SetOpacity();
                StartCoroutine(StopMovementCo());
            }
        }

        private void SetOpacity()
        {
            m_TimeText.color = new Color(m_TextColor.r, m_TextColor.g, m_TextColor.b, 1);
        }
        private void SetTransparent()
        {
            m_TimeText.color = new Color(m_TextColor.r, m_TextColor.g, m_TextColor.b, 0);
        }
        IEnumerator StopMovementCo()
        {
            yield return new WaitForSeconds(lifeTime);
            StopMovement();
        }
        private void StopMovement()
        {
            m_State = MovingState.Stopped;
            ResetPosition();
        }

        private void ResetPosition()
        {
            rectTransform.anchoredPosition = m_InitialAnchorPosition;
            SetTransparent();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                m_State = MovingState.Moving;
                m_FeedBackPlayer.PlayFeedbacks();
                // SetOpacity();
                StartCoroutine(StopMovementCo());
            }
            if (m_State == MovingState.Moving)
            {
                // Move the text upwards over time
                rectTransform.anchoredPosition += Vector2.up * moveSpeed * Time.deltaTime;
            }
        }
    }
}
