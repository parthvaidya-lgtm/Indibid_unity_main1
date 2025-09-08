using System.Collections;
using System.Collections.Generic;
using MoreMountains.Feedbacks;
using Unity.VisualScripting;
using UnityEngine;
namespace com.indibid.runner
{
    public class BollardController : MonoBehaviour
    {
        [SerializeField] private float m_ActavatingValue = -0.9f;
        MMF_Player m_FeedbackPlayer;
        [SerializeField] Transform BollardPole;
        public float position;

        public Collider BollardCollider { get; private set; }

        void Awake()
        {
            m_FeedbackPlayer = GetComponent<MMF_Player>();
            BollardCollider = BollardPole.GetComponent<Collider>();
        }


        void Update()
        {
            if (BollardPole.localPosition.y > m_ActavatingValue)
            {
                if (!BollardCollider.enabled) BollardCollider.enabled = true;
            }
            else
            {
                if (BollardCollider.enabled) BollardCollider.enabled = false;
            }
        }
    }
}
