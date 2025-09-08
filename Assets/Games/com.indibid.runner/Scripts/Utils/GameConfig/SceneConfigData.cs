using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Indibid Runner/Configs/Scene Config", fileName = "SceneConfig", order = 51)]
public class SceneConfigData : ScriptableObject
{
    public string dataId;
    public string dataName;
    public string dataDescription;

    // Add other metadata fields as needed
}
