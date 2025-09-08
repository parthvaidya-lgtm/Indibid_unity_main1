using UnityEngine;

namespace IndibidSdk.Runtime.Physics
{
    [CreateAssetMenu(fileName = "GamePhysicsSettings", menuName = "CreateGamePhysicsSettings", order = 1)]
    public class GamePhysicsSettings : ScriptableObject
    {
        public TextAsset m_layerJsonFile;
        public Vector3 m_Gravity = new Vector3(0, -9.81f, 0);
        public float m_bounceThreshold = 2f;
        public float m_defaultMaxDepenetrationVelocity = 10f;
        public float m_sleepThreshold = 0.005f;
        public float m_defaultContactOffset = 0.01f;
        public int m_defaultSolverIterations = 6;
        public int m_defaultSolverVelocityIterations = 1;
        public bool m_queriesHitBackfaces = false;
        public bool m_queriesHitTriggers = true;
        public SimulationMode m_autoSimulation = SimulationMode.FixedUpdate;
        public bool m_autoSyncTransforms = false;
        public bool m_reuseCollisionCallbacks = true;
    }
}