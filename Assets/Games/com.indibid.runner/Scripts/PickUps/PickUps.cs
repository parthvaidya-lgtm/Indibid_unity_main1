using System;
using System.Collections;
using com.indibid.runner.Events;
using Dreamteck.Forever;
using MoreMountains.Feedbacks;
using UnityEngine;
using static com.indibid.runner.Types;
namespace com.indibid.runner
{
    public class PickUps : MonoBehaviour
    {
        public PickupType type;
        public int value; // e.g., score value for coins, or duration for power-ups
        public LaneRunner laneRunner;
        private MeshRenderer m_MeshRenderer;


        void Awake()
        {
            m_MeshRenderer = GetComponent<MeshRenderer>();
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<LaneRunner>(out laneRunner))
            {
                CollectPickup(other);
            }
        }

        void CollectPickup(Collider player)
        {
            MMF_Player mMF_Player = GetComponent<MMF_Player>();
            switch (type)
            {
                case PickupType.Coin:
                    // MMF_Player mMF_Player1 = laneRunner.GetComponent<MMF_Player>();
                    laneRunner.GetComponent<AudioSource>().Play();
                    // mMF_Player1.PlayFeedbacks(); // Playing Coin Feedback Audio On Player.
                    CoinResetSequence();
                    GSEventHandler.ExecuteEvent(GameEvents.k_OnCoinCollected);
                    // laneRunner
                    break;
                case PickupType.JetPack:
                    mMF_Player.PlayFeedbacks();
                    GSEventHandler.ExecuteEvent(GameEvents.k_OnPowerUpCollected, type);
                    break;
                case PickupType.HighJump:
                    mMF_Player.PlayFeedbacks();
                    GSEventHandler.ExecuteEvent(GameEvents.k_OnPowerUpCollected, type);
                    break;
                case PickupType.Magnet:
                    mMF_Player.PlayFeedbacks();
                    GSEventHandler.ExecuteEvent(GameEvents.k_OnPowerUpCollected, type);
                    break;
                case PickupType.Invincibility:
                    mMF_Player.PlayFeedbacks();
                    GSEventHandler.ExecuteEvent(GameEvents.k_OnPowerUpCollected, type);
                    break;
                case PickupType.TimeUp:
                    mMF_Player.PlayFeedbacks();
                    GSEventHandler.ExecuteEvent(GameEvents.k_OnPowerUpCollected, type);
                    break;
            }
        }

        private void CoinResetSequence()
        {
            StartCoroutine(MeshSequence());
        }
        public void TurnOffMesh()
        {
            m_MeshRenderer.enabled = false;
        }
        public IEnumerator MeshSequence()
        {
            TurnOffMesh();
            yield return new WaitForSeconds(0.6f);
            TurnOnMesh();
        }
        public void TurnOnMesh()
        {

            m_MeshRenderer.enabled = true;
        }
        public IEnumerator ScaleToZeroAndBack(GameObject target, float duration)
        {
            Vector3 originalScale = target.transform.localScale;
            float halfDuration = duration / 2f;

            // Scale to zero
            yield return StartCoroutine(ScaleObject(target, originalScale, Vector3.zero, halfDuration));

            // Scale back to original
            yield return StartCoroutine(ScaleObject(target, Vector3.zero, originalScale, halfDuration * 3));
        }

        private IEnumerator ScaleObject(GameObject target, Vector3 startScale, Vector3 endScale, float duration)
        {
            float elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                target.transform.localScale = Vector3.Lerp(startScale, endScale, elapsedTime / duration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            target.transform.localScale = endScale;
        }
    }
}
