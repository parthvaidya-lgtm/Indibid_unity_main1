using System.Collections.Generic;
using com.indibid.runner.Core;
using UnityEngine;

namespace com.indibid.runner
{
    enum VehicleType
    {
        Car = 0,
        Bus = 1,
    }

    public class MovingObstacles : PlayerIntractionDistanceBase
    {
        public float speed = 10f; // Speed of the obstacle
        public Vector3 direction = Vector3.forward; // Direction of movement (Z-axis in this case)
        public float maxDistance = 200; // Max distance to travel before resetting or despawning
        private Vector3 startPosition;
        public List<StaticObstacle> m_ColumnNeibours = new();

        [SerializeField] private VehicleType vehicleType = VehicleType.Car;

        public bool isObstacleInFrontActive = false;

        public bool shouldDetectUI = true;

        void Start()
        {
            startPosition = transform.position;
            isObstacleInFrontActive = m_ColumnNeibours[0].IsActive;
        }

        public void SetColumn(List<StaticObstacle> ColumnNeibours)
        {
            m_ColumnNeibours = ColumnNeibours;
        }

        protected override void Intract()
        {
            MoveObstacle();
        }

        void MoveObstacle()
        {
            
            if (!GameManager.s_Instance)
            {
                return;
            }
            
            if (!GameManager.s_Instance.m_GameStateManager.IsStateActive<GameStartState>())
            {
                return;
            }

            // Move the obstacle in the specified direction
            if (!m_ColumnNeibours[0].gameObject.activeSelf &&
                shouldDetectUI) // Manually disable obstacles should be consered enabled !
            {
                isObstacleInFrontActive = true;
            }

            if (isObstacleInFrontActive)
            {
                var VehicleLength = (vehicleType == VehicleType.Car) ? 2.7f : 5.2f;
                if (Vector3.Distance(m_ColumnNeibours[0].transform.position, transform.position) < VehicleLength)
                {
                    return;
                }
            }

            transform.Translate(direction * (speed * Time.deltaTime));
            // Reset or despawn the obstacle after it travels a certain distance
            if (Vector3.Distance(startPosition, transform.position) > maxDistance)
            {
                ResetPosition();
            }
        }

        void IsAnBarrierAhead()
        {
        }

        void ResetPosition()
        {
            // Reset to the starting position, or you can destroy the object and spawn a new one
            //transform.position = startPosition;
            //Destroy(gameObject);
        }

        void OnDisable() =>
            transform.position = startPosition;
    }
}