using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Indibid Runner/Configs/Scene Setting", fileName = "SceneSetting", order = 51)]
public class SceneSettings : ScriptableObject
{
    public List<GameObject> PrefabsToInstantiate; // Assign prefabs in the Inspector
}
