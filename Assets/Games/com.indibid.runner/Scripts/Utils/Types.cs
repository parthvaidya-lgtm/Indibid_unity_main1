using System;
using UnityEngine;

namespace com.indibid.runner
{
    public class Types
    {
        [Serializable]
        public struct ObstacleDetails
        {
            public ObstacleType obstacleType;
            public int Lanes;
        }

        public class ObstacleData
        {
            public ObstacleType type;
            public GameObject obstacle;

            public ObstacleData(ObstacleType type, GameObject obstacle)
            {
                this.type = type;
                this.obstacle = obstacle;
            }
        }
        public enum ObstacleType
        {
            JumpingBarriers = 0,
            SlidingBarriers = 1,
            JumpingAndSlidingBarriers = 2,
            BollardBarriers = 3,
            ManholeBarriers = 4,
            Movingvehicle = 5, // Cars !
            MovingvehicleSecondVarient = 6, // Buses
            Branch = 7, // Double lane.
            FlowerBed = 8,// Single Lane Varient
            FlowerBedSecondVarient = 9,
            None = 10,
        }

        public enum PickupType { Coin, JetPack, HighJump, Magnet, Invincibility, TimeUp }
    }
}

