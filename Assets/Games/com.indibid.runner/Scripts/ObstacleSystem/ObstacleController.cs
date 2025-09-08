using System;
using System.Collections.Generic;
using System.Linq;
using Dreamteck.Forever;
using com.indibid.runner.Core;
using com.indibid.runner;
using com.indibid.runner.Events;
using MoreMountains.Tools;
using UnityEditor;
using UnityEngine;
namespace com.indibid.runner
{
    [System.Serializable]
    public class SpawnPoint
    {
        public Vector3 m_SpawnPosition = new();

        public int m_Priority = 0;

        public GameObject m_ObstacleAttached;
        public StaticObstacle m_StaticObstacleComponent;

        public SpawnPoint(Vector3 spawnPoint, int priority)
        {
            m_SpawnPosition = spawnPoint;
            m_Priority = priority;
        }
    }

    public class ObstacleController : MonoBehaviour
    {
        public int m_MaxVerticalSegments = 5;
        private int m_ObstaclesInSegment;
        [SerializeField] GameObject m_StaticObstaclePrefab;
        public List<StaticObstacle> m_SpawnedObstacles = new(); // this is just a debug list !
        LevelSegment m_LevelSegment;
        [SerializeField] float LaneWidth = 9f;
        public Vector3 startPoint = new Vector3(-3f, 0.5f, -40f); // Starting point of the tile
        [SerializeField] private List<SpawnPoint> spawnPoints;
        private List<com.indibid.runner.Types.ObstacleType> m_ObstacleType;
        int[] m_CustomPriority = { 9, 13, 11, 12, 10, 14, 0, 7, 2, 6, 1, 8, 3, 4, 5 };
        int[] m_NewCustomPriority = { 9, 13, 11, 12, 10, 14, 0, 7, 2, 6, 1, 8, 3, 4, 5 };

        Difficulty m_TileDifficulty = Difficulty.Easy;  //This will be set from the random sequence generator
        public Difficulty TileDifficulty { get => m_TileDifficulty; set => m_TileDifficulty = value; }
        bool isInitialized = false;
        static bool HasGameStarted = false;

        void Awake()
        {
            m_LevelSegment = GetComponent<LevelSegment>();
            // GSEventHandler.RegisterEvent(GameEvents.k_OnPlayerStartedRunning, OnGameHasStarted);
            GSEventHandler.RegisterEvent<LaneRunner>(GameEvents.k_OnCharacterReady, OnGameHasStarted);
        }

        private void OnGameHasStarted(LaneRunner laneRunner)
        {
            HasGameStarted = true;
            if (!isInitialized)
            {
                GetCurrentDifficultyForTile();
                ActivateObstacles();
            }
                
        }

        void Start()
        {
            if(!HasGameStarted) return;
            GetCurrentDifficultyForTile();
            ActivateObstacles();
            isInitialized = true;
        }
        public int GetIndexOfCurrentTile()
        {
            return GameManager.s_Instance.GetCurrentTileIndex();
        }

        private void GetCurrentDifficultyForTile()
        {
            TileDifficulty = GameManager.s_Instance.IncrementCurrentTile();
            // Segments will also later will set according to difficulty.
            GameConfig m_GameConfig = GameManager.s_Instance.GetAllDifficultySettings().Find(config => config.m_Difficulty == TileDifficulty).m_GameConfig;
            m_ObstaclesInSegment = m_GameConfig.m_ObstaclesPerTile;
            var SequenceGenerator = new ObstacleSequenceGenerator(m_GameConfig.m_MasterSeedValue);
            m_ObstacleType = SequenceGenerator.GenerateSequence(GameManager.s_Instance.m_CurrentActivatedTileIndex, spawnPoints.Count);
        }

        void OnEnable()
        {

        }
        void OnDisable()
        {
            //DeactiveObstacles();
            if (!isInitialized) return;
            try
            {
                GetCurrentDifficultyForTile();
                ActivateObstacles();
            }
            catch
            {
                Debug.LogWarning("Disable the Obstacles Properly");
            }
        }
        void ActivateObstacles()
        {
            int NumberOfObstacles = m_ObstaclesInSegment;

            if (NumberOfObstacles > spawnPoints.Count) // if number of obstacle is greater than spawnpoints then reset !
            {
                NumberOfObstacles = spawnPoints.Count;
            }
            List<SpawnPoint> priorityBase = new List<SpawnPoint>(spawnPoints);
            priorityBase.Sort((x, y) => x.m_Priority.CompareTo(y.m_Priority));
            for (int i = 0; i < NumberOfObstacles; i++)
            {


                if (priorityBase[i].m_ObstacleAttached == null)
                {
                    continue;
                }
                StaticObstacle staticObstacle;
                if (priorityBase[i].m_ObstacleAttached.TryGetComponent<StaticObstacle>(out staticObstacle))
                {
                    staticObstacle.Type = m_ObstacleType[i];
                    staticObstacle.SetRowNeibours
                    (SetRow(priorityBase[i], staticObstacle));
                    staticObstacle.SetColumnNeibours
                    (SetColum(priorityBase[i], staticObstacle));
                    if (staticObstacle.CanThisBeEnabled())
                        staticObstacle.SetObstacleActive(this);
                }

            }
        }
        void DeactiveObstacles()
        {

        }

        private List<StaticObstacle> SetRow(SpawnPoint spawnPoint, StaticObstacle obstacle)
        {
            int index = spawnPoints.IndexOf(spawnPoint);
            if (index % 3 == 0)
            {
                obstacle.SetRowIndex(1);
                return new List<StaticObstacle> { spawnPoints[index + 1].m_StaticObstacleComponent, spawnPoints[index + 2].m_StaticObstacleComponent };

            }
            else if (index % 3 == 1)
            {
                obstacle.SetRowIndex(2);
                return new List<StaticObstacle> { spawnPoints[index - 1].m_StaticObstacleComponent, spawnPoints[index + 1].m_StaticObstacleComponent };
            }
            else if (index % 3 == 2)
            {
                obstacle.SetRowIndex(3);
                return new List<StaticObstacle> { spawnPoints[index - 1].m_StaticObstacleComponent, spawnPoints[index - 2].m_StaticObstacleComponent };
            }
            else
            {
                throw new Exception("Can not find the spawn point");
            }
        }
        private List<StaticObstacle> SetColum(SpawnPoint spawnPoint, StaticObstacle obstacle)
        {
            int index = spawnPoints.IndexOf(spawnPoint);
            List<StaticObstacle> staticObstacles = new List<StaticObstacle> { };

            if (index - 3 > 0)
            {
                StaticObstacle before = spawnPoints[index - 3].m_StaticObstacleComponent; // this workis if the number of row is 3
                staticObstacles.Add(before);
            }
            if (index + 3 < spawnPoints.Count) // works for only 5 colums.
            {
                StaticObstacle after = spawnPoints[index + 3].m_StaticObstacleComponent; // this workis if the number of row is 3
                staticObstacles.Add(after);
            }

            return staticObstacles;
        }

        private List<SpawnPoint> SetSpawnPoints(float length, float laneWidth)
        {
            List<SpawnPoint> spawnPoints = new List<SpawnPoint>();

            // Loop through the length of the tile
            if (m_MaxVerticalSegments == 0)
            {
                m_SpawnedObstacles = null;
                spawnPoints = null;
                throw new InvalidOperationException("Vertical Segments are set to zero.");
            }
            for (float z = 0; z < length; z += length / m_MaxVerticalSegments)
            {
                // Loop through the width of the tile
                for (float x = 0; x < laneWidth; x += laneWidth / 3)
                {
                    // Calculate the spawn point position
                    Vector3 spawnPoint = startPoint + new Vector3(x, 0, z);
                    int priority = m_CustomPriority[spawnPoints.Count];
                    SpawnPoint localSpawnPoint = new SpawnPoint(spawnPoint, priority);
                    spawnPoints.Add(localSpawnPoint);
                }
            }
            return spawnPoints;
        }

        [MMInspectorButton("ResetPriority")]
        public bool ResetPriorityButton;
        void ResetPriority()
        {
            for (int i = 0; i < spawnPoints.Count; i++)
            {
                spawnPoints[i].m_Priority = m_NewCustomPriority[i];
            }
        }

        private float GetLength()
        {
            return m_LevelSegment.GetBounds().size.z;// Z is the length
        }


#if UNITY_EDITOR
        [MMInspectorButton("SpawnObstacles")]

        public bool SpawnObstaclesButton;

        void SpawnObstacles()
        {

            if (m_StaticObstaclePrefab == null) return;
            DestroyOldObstacles();
            m_SpawnedObstacles = GetComponentsInChildren<StaticObstacle>().ToList();
            int NumberOfObstacles = spawnPoints.Count;

            m_LevelSegment = GetComponent<LevelSegment>();
            float Length = GetLength();
            spawnPoints = SetSpawnPoints(Length, LaneWidth);

            for (int i = 0; i < NumberOfObstacles; i++)
            {
                GameObject obs = (GameObject)PrefabUtility.InstantiatePrefab(m_StaticObstaclePrefab, transform);
                StaticObstacle staticObs = obs.GetComponent<StaticObstacle>();
                obs.transform.localPosition = spawnPoints[i].m_SpawnPosition;
                m_SpawnedObstacles.Add(staticObs);
                spawnPoints[i].m_ObstacleAttached = obs;
                spawnPoints[i].m_StaticObstacleComponent = staticObs;

            }
        }

        private void DestroyOldObstacles()
        {
            foreach (StaticObstacle obstacle in m_SpawnedObstacles)
            {
                DestroyImmediate(obstacle.gameObject, true);
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.blue;

            GUIStyle style = new GUIStyle();
            style.normal.textColor = Color.red;
            style.fontSize = 20; // Optionally, set the font size

            // Use Handles.Label to display the number as text
            foreach (SpawnPoint point in spawnPoints)
            {
                Gizmos.DrawSphere(point.m_SpawnPosition, 1);
                Handles.Label(point.m_SpawnPosition + Vector3.up * 1.5f, point.m_Priority.ToString(), style); // Display the number above the object
            }
        }
#endif
    }
}
