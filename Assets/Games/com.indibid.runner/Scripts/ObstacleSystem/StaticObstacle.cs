using System;
using System.Collections.Generic;
using MoreMountains.Feedbacks;
using UnityEngine;
using static com.indibid.runner.Types;

// Shift These to maybe a manager class !!!!

namespace com.indibid.runner
{
    [System.Serializable]
    public class CoinLayout
    {
        public GameObject[] coinPrefabs;
        public ObstacleType obstacleType;
    }

    public class StaticObstacle : ObstacleTrigger
    {
        public bool forceSet = false;
        public ObstacleType forceSetType;

        bool isActive = false;

        // private ObstacleType type;
        public int m_Priority = 0;
        public GameObject[] ObstaclePrefab;
        public GameObject m_ActiveObstacle;
        public MMF_Player m_ObstacleFeedback;
        public List<StaticObstacle> m_CloseObstacles = new();
        public List<StaticObstacle> m_RowNeibours = new();
        public List<StaticObstacle> m_ColumnNeibours = new();
        ObstacleController m_ParentController;

        [SerializeField] GameObject m_AttachedCoins;

        public GameObject AttachedCoins
        {
            get { return m_AttachedCoins; }
        }

        public Vector3 CachedPosition { get; private set; }
        public Quaternion CachedRotation { get; private set; }
        public CoinLayout[] m_CoinLayoutForObstacles;
        public LayerMask obsatcleLayer;
        public LayerMask platformLayer;

        int m_RowIndex = 0;

        public bool IsActive
        {
            get => isActive;
            set
            {
                SetObstacleDeactive();
                int index = GetObstacleIndex();
                if (index == ObstaclePrefab.Length) return;
                if (ObstaclePrefab[index] == null) return;
                ActiveObstacle = ObstaclePrefab[index];
                ObstaclePrefab[index].SetActive(value);
                SetCoinsEnable();
                SetPositionAndRotation();
                if (ActiveObstacle.TryGetComponent<MovingObstacles>(out MovingObstacles component))
                {
                    component.SetColumn(m_ColumnNeibours);
                }

                isActive = value;
                if (AttachedCoins != null) AttachedCoins.SetActive(!isActive);
            }
        }

        void Awake()
        {
            CachedPosition = transform.localPosition;
            CachedRotation = transform.localRotation;
        }

        private void SetCoinsEnable()
        {
            foreach (CoinLayout layouts in m_CoinLayoutForObstacles)
            {
                if (layouts.obstacleType == type)
                {
                    int index = GetRandomCoinIndex(layouts.coinPrefabs);
                    GameObject coins = layouts.coinPrefabs[index];
                    if (coins != null)
                        coins.SetActive(true);
                }
                else
                {
                    
                }
            }
        }

        void ForceSetType(ObstacleType type)
        {
            forceSet = true;
            forceSetType = type;
            IsActive = true;
        }

        internal void SetRowIndex(int index)
        {
            m_RowIndex = index;
        }

        // Logic to check the row and colum for the obstacle is right or not !
        public bool CanThisBeEnabled()
        {
            // transform.localPosition = CachedPosition;
            // transform.localRotation = CachedRotation;
            if (Type == ObstacleType.Branch) // Move this alignment and rotation stuff to the obstacle prfab itself !
            {
            }

            // if (Type == ObstacleType.FlowerBedSecondVarient) // we dont have flowere beds any more !
            // {
            //     SetRotationForFlowerBed();
            //     SetAlignment(GetPosition());
            // }
            if (m_RowIndex == 1) // the Obstacle is the first in the row I can be enabled.
            {
                return true;
            }

            if (m_RowIndex == 2 &&
                Type == ObstacleType.Branch) // we cant spawn branches and fire hydrants in the middle lane !;
            {
                return false;
            }

            // else
            // { // We need to check if their is any double lane obstacle before or after It.
            //     foreach (StaticObstacle obstacle in m_RowNeibours)
            //     {
            //         if (!obstacle.IsActive) continue;
            //         if (obstacle.Type == ObstacleType.Branch)
            //         {
            //             return false;
            //         }
            //         // if (obstacle.Type == ObstacleType.FlowerBedSecondVarient)
            //         // {
            //         //     return false;
            //         // }
            //     }
            return true;

            // }
        }

        private void SetPositionAndRotation()
        {
            if (Type == ObstacleType.Branch) // Move this alignment and rotation stuff to the obstacle prfab itself !
            {
                SetRotationForBranch();
                SetAlignment(GetPosition());
            }
        }

        private Vector3 GetPosition()
        {
            return transform.position;
        }

        // This code needs to be moved to alignment !
        private void SetAlignment(Vector3 position)
        {
            if (m_RowIndex == 1)
            {
                transform.position = new Vector3(GetPosition().x - 2.5f, GetPosition().y, GetPosition().z);
            }

            if (m_RowIndex == 3)
            {
                transform.position = new Vector3(GetPosition().x + 2.5f, GetPosition().y, GetPosition().z);
            }
        }

        private void SetRotationForBranch()
        {
            if (m_RowIndex == 1)
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }

            if (m_RowIndex == 3)
            {
                transform.rotation = Quaternion.Euler(0, 180, 0);
            }
        }

        private void SetRotationForFlowerBed()
        {
            if (m_RowIndex == 1)
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }

            if (m_RowIndex == 3)
            {
                transform.rotation = Quaternion.Euler(0, 180, 0);
            }
        }

        public ObstacleType Type
        {
            get => type;
            set => type = value;
        }

        public GameObject ActiveObstacle
        {
            get => m_ActiveObstacle;
            set { m_ActiveObstacle = value; }
        }


        public void SetRowNeibours(List<StaticObstacle> RowNeibours)
        {
            m_RowNeibours = RowNeibours;
        }

        public void SetColumnNeibours(List<StaticObstacle> ColumnNeibours)
        {
            m_ColumnNeibours = ColumnNeibours;
        }

        void OnTriggerEnter(Collider other)
        {
            try
            {
            }
            catch
            {
                // Debug.Log("GOd Forgive me ");
            }
        }

        /// <summary>
        /// Get a random Obstacle Index.
        /// </summary>
        /// <returns></returns>
        private int GetObstacleIndex()
        {
            if (forceSet) return (int)forceSetType;
            int type = (int)Type;
            return type;
        }

        private int GetRandomCoinIndex(GameObject[] layouts)
        {
            if (m_ParentController)
            {
                UnityEngine.Random.InitState(GetObstacleIndex() + m_ParentController.GetIndexOfCurrentTile());
            }
            else
            {
                UnityEngine.Random.InitState(GetObstacleIndex());
            }

            int randomInt =
                UnityEngine.Random.Range(0,
                    layouts.Length); // Generates a random integer between 0 (inclusive) and 100 (exclusive)
            return randomInt;
        }

        private int ChangeType(int type)
        {
            if (IsValidType(type))
            {
                return type;
            }

            if (type > 0)
            {
                return type - 1;
            }
            else
            {
                return type + 1;
            }
        }

        private bool IsValidType(int type)
        {
            if (type >= ObstaclePrefab.Length) return false;
            if (ObstaclePrefab[type] == null)
            {
                return false;
            }

            return true;
        }

        void OnEnable()
        {
        }

        void OnDisable()
        {
        }

        public void SetObstacleActive(ObstacleController obstacleController)
        {
            m_ParentController = obstacleController;
            //SetBollardObstacle(1);
            IsActive = true;
        }

        public void SetObstacleDeactive() // this disable all objects!
        {
            DeactivateChildrens();
            for (int i = 0; i < ObstaclePrefab.Length; i++)
            {
                if (ObstaclePrefab[i] != null)
                {
                    ObstaclePrefab[i].SetActive(false);
                    //ObstaclePrefab[i].transform.localPosition = Vector3.zero;
                    forceSet = false;
                }
            }

            DisableCoinLayouts();
            transform.localPosition = CachedPosition;
            transform.localRotation = CachedRotation;

            ActiveObstacle = null;
        }

        private void DisableCoinLayouts()
        {
            foreach (CoinLayout layouts in m_CoinLayoutForObstacles)
            {
                foreach (GameObject coinCollection in layouts.coinPrefabs)
                {
                    if (coinCollection != null) coinCollection.SetActive(false);
                }
            }
            if (AttachedCoins != null) AttachedCoins.SetActive(false);
        }

        private void DeactivateChildrens()
        {
        }

        public void SetBollardObstacle(int lanesToCover)
        {
            // StaticObstacle[] staticObstacles = m_ParentController.GetComponentsInChildren<StaticObstacle>();
            //
            // foreach (StaticObstacle obstacle in staticObstacles)
            // {
            //     if (obstacle == this && Type == ObstacleType.BollardBarriers) // change the current obs into bollard
            //     {
            //
            //         if (ObstaclePrefab[3].TryGetComponent<MMF_Player>(out MMF_Player player))
            //             player.InitialDelay = 4;
            //
            //
            //         //force to make the row bollard.
            //         foreach (StaticObstacle obs in m_RowNeibours)
            //         {
            //             obs.Type = ObstacleType.BollardBarriers;
            //             obs.ForceSetType(ObstacleType.BollardBarriers);
            //             // IsActive = true;
            //         }
            //     }
            //     // IsActive = true;
            //
            // }
        }

        public ObstacleType GetObstacleType()
        {
            return Type;
        }
    }
}