using System.Collections;
using System.Collections.Generic;
using IndibidSdk.Runtime.Utilities;
using UnityEngine;

namespace IndibidSdk.Runtime.Physics
{
    using Physics = UnityEngine.Physics;
    
    public class IBPhysicsSettingsManager : IBStaticObjectSingleton<IBPhysicsSettingsManager>
    {
        protected override bool m_DontDestroyOnLoad => false;

        [SerializeField] private GamePhysicsSettings m_Settings;
        
        public void SetLayersAndPhysics()
        {
            SetPhysics(m_Settings);
            SetLayers(m_Settings.m_layerJsonFile);
        }

        public void SetPhysics(GamePhysicsSettings settings)
        {
            Physics.gravity = settings.m_Gravity;
            Physics.bounceThreshold = settings.m_bounceThreshold;
            Physics.defaultMaxDepenetrationVelocity = settings.m_defaultMaxDepenetrationVelocity;
            Physics.sleepThreshold = settings.m_sleepThreshold;
            Physics.defaultContactOffset = settings.m_defaultContactOffset;
            Physics.defaultSolverIterations = settings.m_defaultSolverIterations;
            Physics.defaultSolverVelocityIterations = settings.m_defaultSolverVelocityIterations;
            Physics.queriesHitBackfaces = settings.m_queriesHitBackfaces;
            Physics.queriesHitTriggers = settings.m_queriesHitTriggers;
            Physics.simulationMode = settings.m_autoSimulation;
            Physics.autoSyncTransforms = settings.m_autoSyncTransforms;
            Physics.reuseCollisionCallbacks = settings.m_reuseCollisionCallbacks;
        }

        public void SetLayers(TextAsset layerFile)
        {
            string jsonData = layerFile.text;
            LayerList _layers = JsonUtility.FromJson<LayerList>(jsonData);
            Debug.Log("Reading layer file, layers combination count: " + _layers.layerIDs.Count);

            foreach (LayerID id in _layers.layerIDs)
            {
                int l1 = id.layer1;
                int l2 = id.layer2;
                bool b1 = id.doCollide;
                Physics.IgnoreLayerCollision(l1, l2, !b1);
            }
        }

        public static void SetLayersAndPhysicsStatic(GamePhysicsSettings settings)
        {
            Instance.m_Settings = settings;
            Instance.SetLayersAndPhysics();
        }
    }
}