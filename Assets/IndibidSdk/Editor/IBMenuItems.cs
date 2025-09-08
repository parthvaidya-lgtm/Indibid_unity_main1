using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace IndibidSdk.Editor
{
    public static class IBMenuItems
    {
        [MenuItem("Indibid SDK/Generate Game Physics Settings")]
        public static void OpenPhysicsLayerSettingsWindow()
        {
            CreateLayerFile.GeneratePhysicsSettings();
        }
    }
}
