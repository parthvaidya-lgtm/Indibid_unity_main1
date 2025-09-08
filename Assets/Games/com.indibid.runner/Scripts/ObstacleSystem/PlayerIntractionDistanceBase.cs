using System;
using com.indibid.runner.Core;
using UnityEngine;
namespace com.indibid.runner
{
    public class PlayerIntractionDistanceBase : MonoBehaviour
    {
        public enum PlayState
        {
            Incomplete = 0,
            Completed = 1,
        }
        [SerializeField] private float range = 50;

        protected PlayState m_Progress = PlayState.Incomplete;

        protected float Range { get => range; set => range = value; }

        void Update()
        {
            if (PlayerInRange())
            {
                Intract();
            }
        }

        protected virtual void Intract()
        {

        }

        private bool PlayerInRange()
        {
            if (Vector3.Distance(GameManager.s_Instance.m_LaneRunner.transform.position, transform.position) < Range)
            {
                return true;
            }
            return false;

        }

    }
}
