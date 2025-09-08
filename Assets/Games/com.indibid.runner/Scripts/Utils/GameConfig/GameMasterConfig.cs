using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace com.indibid.runner
{
    [CreateAssetMenu(menuName = "Indibid Runner/Configs/Master Config", fileName = "MasterConfig", order = 51)]
    public class GameMasterConfig : ScriptableObject
    {
        public List<GameConfigInfo> m_GameConfigMappings = new List<GameConfigInfo>();

        public GameConfig GetGameConfig(Difficulty difficulty)
        {
            foreach (var mapping in m_GameConfigMappings)
            {
                if (mapping.m_Difficulty == difficulty)
                    return mapping.m_GameConfig;
            }

            Debug.LogError($"Couldn't find Game Config with difficulty {difficulty}!");
            return null;
        }


        [System.Serializable]
        public struct GameConfigInfo
        {
            public Difficulty m_Difficulty;
            public GameConfig m_GameConfig;
        }
    }
}