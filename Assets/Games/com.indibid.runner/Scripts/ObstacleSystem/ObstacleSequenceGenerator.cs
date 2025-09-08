
using System.Collections.Generic;
using com.indibid.runner;
using UnityEngine;
using static com.indibid.runner.Types;

namespace com.indibid.runner
{
    public class ObstacleSequenceGenerator //, ISequenceGenerator
    {
        //public enum ObstacleType { LowWall, SmallHurdle, MovingBarrier, FastSpike, SpinningBlade }
        private int difficultyLevel;
        private string seed;
        // Define available obstacles per difficulty
        private ObstacleType[] easyObstacles = { ObstacleType.JumpingAndSlidingBarriers, ObstacleType.BollardBarriers, ObstacleType.FlowerBed, ObstacleType.FlowerBedSecondVarient };
        private ObstacleType[] mediumObstacles = { ObstacleType.JumpingBarriers, ObstacleType.Movingvehicle, ObstacleType.MovingvehicleSecondVarient };
        private ObstacleType[] hardObstacles = { ObstacleType.Movingvehicle,ObstacleType.BollardBarriers, ObstacleType.ManholeBarriers, ObstacleType.Branch, };

        private List<ObstacleType> m_ObstacleType;
        public ObstacleSequenceGenerator(string seed)
        {
            this.seed = seed;
            difficultyLevel = int.Parse(seed[0].ToString()); // Get difficulty from seed
        }

        public string SeedValue { get => seed; set => seed = value; }

        public List<ObstacleType> GenerateSequence(int tileIndex, int spawnPoints)
        {
            m_ObstacleType = new List<ObstacleType>();
            for (int i = 0; i < spawnPoints; i++)
            {
                m_ObstacleType.Add(GetObstacleForSpawnPoint(tileIndex, (tileIndex * spawnPoints + i) % 3, spawnPoints + i));
            }
            return m_ObstacleType;
        }

        // Method to determine which obstacle will spawn at an active spawn point
        public ObstacleType GetObstacleForSpawnPoint(int tileIndex, int rowIndex, int spawnPointIndex)
        {
            // Step 1: Determine obstacle difficulty
            ObstacleType[] selectedObstaclePool = DetermineObstacleDifficulty(tileIndex, rowIndex, spawnPointIndex);
            // Step 2: Select specific obstacle from the pool
            int obstacleIndex = DetermineObstacleIndex(tileIndex, rowIndex, spawnPointIndex, selectedObstaclePool.Length);
            //            Debug.Log("Obstacle Type ### " + obstacleIndex + "-" + "-" + selectedObstaclePool[0]);
            return selectedObstaclePool[obstacleIndex];
        }
        // Determine the obstacle pool (Easy, Medium, Hard) based on difficulty
        private ObstacleType[] DetermineObstacleDifficulty(int tileIndex, int rowIndex, int spawnPointIndex)
        {
            int combinedIndex = tileIndex * 100 + rowIndex * 10 + spawnPointIndex;
            int day = int.Parse(seed.Substring(1, 2));
            int month = int.Parse(seed.Substring(3, 2));
            int year = int.Parse(seed.Substring(5, 2));
            // Calculate obstacle difficulty score
            int obstacleScore = (combinedIndex + day * month * year + spawnPointIndex * 19 + tileIndex * 37) % 100;
            // Choose obstacle pool based on difficulty
            if (difficultyLevel == 1) // Easy
            {
                if (obstacleScore < 50) return easyObstacles;   // 70% chance of Easy
                else if (obstacleScore < 70) return mediumObstacles; // 20% chance of Medium
                else return hardObstacles;  // 10% chance of Hard
            }
            else if (difficultyLevel == 2) // Medium
            {
                if (obstacleScore < 40) return easyObstacles;   // 40% chance of Easy
                else if (obstacleScore < 80) return mediumObstacles; // 40% chance of Medium
                else return hardObstacles;  // 20% chance of Hard
            }
            else // Hard
            {
                if (obstacleScore < 20) return easyObstacles;   // 20% chance of Easy
                else if (obstacleScore < 60) return mediumObstacles; // 40% chance of Medium
                else return hardObstacles;  // 40% chance of Hard
            }
        }
        // Determine which specific obstacle to spawn from the selected pool
        private int DetermineObstacleIndex(int tileIndex, int rowIndex, int spawnPointIndex, int poolSize)
        {
            int combinedIndex = tileIndex * 100 + rowIndex * 10 + spawnPointIndex;
            int day = int.Parse(seed.Substring(1, 2));
            int month = int.Parse(seed.Substring(3, 2));
            int year = int.Parse(seed.Substring(5, 2));
            // Deterministically select an obstacle within the given pool
            return (combinedIndex + day * month * year + spawnPointIndex * 23 + tileIndex * 41) % poolSize;
        }
    }
}