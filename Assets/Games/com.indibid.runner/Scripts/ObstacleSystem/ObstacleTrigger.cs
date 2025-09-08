using com.indibid.runner.Events;
using Dreamteck.Forever;
using MoreMountains.Feedbacks;
using UnityEngine;
using static com.indibid.runner.Types;
namespace com.indibid.runner
{
    public class ObstacleTrigger : SegmentObjectSettings
    {
        private const string PlayerTag = "Player";
        [SerializeField]protected Types.ObstacleType type;
        void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<LaneRunner>(out var laneRunner)) // will have to find something else to identify player
            {
                MMF_Player mMF_Player = GetComponent<MMF_Player>();
                mMF_Player?.PlayFeedbacks();
                ObstacleData obstacleData = new ObstacleData(type, gameObject);
                GSEventHandler.ExecuteEvent(GameEvents.k_OnPlayerHit, obstacleData);
            }
        }

    }
}
