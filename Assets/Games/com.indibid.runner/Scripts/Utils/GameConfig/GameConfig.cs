using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace com.indibid.runner
{
    [CreateAssetMenu(menuName = "Indibid Runner/Configs/Game Config", fileName = "GameConfig", order = 51)]
    public class GameConfig : ScriptableObject
    {
        public string m_MasterSeedValue = "1311299";
        public float m_PlayerAccelerationEverySector = 5f;
        public float m_SectorSize = 100f;
        public float m_MaxSpeed = 50f;
        public int m_GameTimeInSeconds = 300;
        [SerializeField]
        [Range(0, 9)]
        public int m_MinObstaclesPerTile = 0;
        [SerializeField]
        [Range(0, 9)]
        public int m_MaxObstaclesPerTile = 1;

        [SerializeField]
        [Range(0, 15)]
        public int m_ObstaclesPerTile = 1;

        [Range(0, 100)]
        public int m_EasyTileProbability = 0;
        [Range(0, 100)]
        public int m_MediumTileProbability = 0;
        [Range(0, 100)]
        public int m_HardTileProbability = 0;

        private void OnValidate()
        {
            if (m_MaxObstaclesPerTile < m_MinObstaclesPerTile)
            {
                m_MinObstaclesPerTile = m_MaxObstaclesPerTile - 1;
            }
            ValidateHard();
            ValidateMedium();
            ValidateEasy();
        }

        private void ValidateHard()
        {
            if (m_HardTileProbability > (100 - (m_MediumTileProbability + m_EasyTileProbability)))
            {
                m_HardTileProbability = (100 - (m_MediumTileProbability + m_EasyTileProbability));
            }
        }

        private void ValidateMedium()
        {
            if (m_MediumTileProbability > (100 - (m_EasyTileProbability + m_HardTileProbability)))
            {
                m_MediumTileProbability = (100 - (m_EasyTileProbability + m_HardTileProbability));
            }
        }

        private void ValidateEasy()
        {
            if (m_EasyTileProbability > (100 - (m_MediumTileProbability + m_HardTileProbability)))
            {
                m_EasyTileProbability = (100 - (m_MediumTileProbability + m_HardTileProbability));
            }
        }
    }

    public enum Difficulty
    {
        Easy = 1,
        Medium = 2,
        Hard = 3,
        Practice = 4
    }
}