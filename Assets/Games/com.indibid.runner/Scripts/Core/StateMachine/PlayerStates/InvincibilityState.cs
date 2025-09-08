using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Composition.Hosting;
using com.indibid.runner.Events;
using Dreamteck.Forever;
using MoreMountains.Feedbacks;
using UnityEngine;
using static com.indibid.runner.Types;
namespace com.indibid.runner.Core
{
    public class InvincibilityState : PlayerState
    {
        bool inProgress = false;
        private Progress stateProgress;
        private float timeSinceStart;
        private float durationTime = 10f;
        private float InvincibilityRadius = 1.5f;
        PlayerStateData m_PlayerData;
        [SerializeField] ParticleSystem ShieldPrefab;
        [SerializeField] MMF_Player mMF_Player;
        [SerializeField] LayerMask obstacleLayerMask;
        [SerializeField] LayerMask elevatedLayerMask;

        List<GameObject> disabledObstacles = new List<GameObject>();

        private bool IsCollide = false;
        protected override void InitializePlayerState(PlayerStateData playerData)
        {
            base.InitializePlayerState(playerData);
            m_PlayerData = playerData;
            GSEventHandler.RegisterEvent<PickupType>(GameEvents.k_OnPowerUpCollected, OnPickUpCollected);

        }

        private void OnPickUpCollected(PickupType type)
        {
            if (type == PickupType.Invincibility)
            {
                GSEventHandler.ExecuteEvent(GameEvents.k_OnPowerUpUIUpdate, PickupType.Invincibility, durationTime, true);
                inProgress = true;
                if (stateProgress == Progress.Active)
                {
                    timeSinceStart = 0;
                    ShieldPrefab.Clear();
                    // Play the particle system again from the start
                    ShieldPrefab.Play();

                }
            }
        }

        public override bool CanStart()
        {
            return inProgress && stateProgress != Progress.Active;
        }

        public override bool CanStop()
        {
            if (timeSinceStart > durationTime || !IsCollide)
            {
                timeSinceStart = 0f;
                return true;
            }
            return false;
        }

        public override void InActiveUpdate()
        {
        }


        public override void Started()
        {
            stateProgress = Progress.Active;
            IsCollide = true;
            ShieldPrefab.gameObject.SetActive(true);
            GSEventHandler.RegisterEvent<ObstacleData>(GameEvents.k_OnPlayerHit, DisableObstacles);
        }

        public override void Stopped()
        {
            GSEventHandler.UnregisterEvent<ObstacleData>(GameEvents.k_OnPlayerHit, DisableObstacles);
            stateProgress = Progress.Completed;
            inProgress = false;
            GSEventHandler.ExecuteEvent(GameEvents.k_OnPowerUpRanout, PickupType.Invincibility);
            RenableObstacles();
            //LevelSegment.onSegmentEntered += RenableObstacles;
            if (ShieldPrefab != null)
            {
                ShieldPrefab.gameObject.SetActive(false);
            }
        }

        private void RenableObstacles(LevelSegment segment)
        {
            // throw new NotImplementedException();
            foreach (GameObject item in disabledObstacles)
            {
                item.SetActive(true);
            }
            disabledObstacles.Clear();
        }

        private void RenableObstacles()
        {
            StartCoroutine(RenableObstaclesCo());
        }
        IEnumerator RenableObstaclesCo()
        {
            yield return new WaitForSeconds(0.8f);
            foreach (GameObject item in disabledObstacles)
            {
                item.SetActive(true);
            }
            disabledObstacles.Clear();
        }
        private bool PlayerOutRange()
        {
            if (Vector3.Distance(GameManager.s_Instance.m_LaneRunner.transform.position, transform.position) > 2)
            {
                return true;
            }
            return false;
        }

        public override void UpdateState()
        {
            timeSinceStart += Time.deltaTime;
            // DisableObstacles();
        }

        private void DisableObstacles(ObstacleData obj)
        {
            Collider[] Obstacles = Physics.OverlapSphere(transform.position, InvincibilityRadius, obstacleLayerMask);
            Collider[] Elevated = Physics.OverlapSphere(transform.position, InvincibilityRadius, elevatedLayerMask, QueryTriggerInteraction.Collide);
            foreach (Collider Elevate in Elevated)
            {
                var ChooseRandom = Elevate.GetComponentInParent<ChooseRandom>();
                if (ChooseRandom != null)
                {
                    ChooseRandom.gameObject.SetActive(false);
                    if (IsCollide)
                    {
                        mMF_Player.PlayFeedbacks();
                        IsCollide = false;
                    }
                    disabledObstacles.Add(ChooseRandom.gameObject);
                }
            }
            foreach (Collider Obstacle in Obstacles)
            {
                Obstacle.gameObject.SetActive(false);
                if (IsCollide)
                {
                    mMF_Player.PlayFeedbacks();
                    IsCollide = false;
                }
                disabledObstacles.Add(Obstacle.gameObject);
            }
        }
    }
}