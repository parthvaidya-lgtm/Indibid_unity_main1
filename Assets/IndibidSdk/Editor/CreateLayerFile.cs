using System.Collections.Generic;
using System.IO;
using IndibidSdk.Editor.Utils;
using IndibidSdk.Runtime.Physics;
using UnityEngine;
using UnityEditor;

namespace IndibidSdk.Editor
{
    public class CreateLayerFile
    {
        //static string SaveFilePath = "Assets/Resources/Settings/Physics_Layers/playstarz_unity_main/playstarz_unity_main_layerfile.json";
        static LayerList l1 = new LayerList();
        private static int MAX_Layers = 31;
        private static int tmpColumn;
        
        static void MakeLayerFile(string path)
        {
            l1.layerIDs = new List<LayerID>();
            tmpColumn = 0;
            for (int i = 0; i <= MAX_Layers; i++)
            {
                for (int j = MAX_Layers; j >= tmpColumn; j--)
                {
                    if (!string.IsNullOrEmpty(LayerMask.LayerToName(i)) && !string.IsNullOrEmpty(LayerMask.LayerToName(j)))
                    {
                        //Debug.Log("intercollison with " + LayerMask.LayerToName(gameObject.layer) + " and " + LayerMask.LayerToName(i) + " isIgnored: " + Physics.GetIgnoreLayerCollision(gameObject.layer, i));
                        LayerID tmpid = new LayerID();
                        tmpid.layer1 = i;
                        tmpid.layer2 = j;
                        tmpid.doCollide = !Physics.GetIgnoreLayerCollision(i, j);
                        l1.layerIDs.Add(tmpid);
                    }
                }
                tmpColumn += 1;
            }
            string layerjson = JsonUtility.ToJson(l1, false);

            // Write JSON to file.
            File.WriteAllText(path, layerjson);
            AssetDatabase.Refresh();
            Debug.Log("Layerfile Created at "+ path);
        }

        public const string RESOURCES_PATH = "Assets/Resources";
        public const string SETTINGS_FOLDERNAME = "PhysicsSettings";
        public const string PHYSICS_LAYERS_FOLDERNAME = "Physics_Layers";
        public const string LAYERFILE_SUFFIX = "_layerfile";
        public const string LAYERFILE_EXT = ".json";

        public static void GeneratePhysicsSettings()
        {
            var asset = IBEditorUtils.LoadOrCreateScriptableObjectResource<GamePhysicsSettings>("GamePhysicsSettings", subDirectoryPath: SETTINGS_FOLDERNAME);
            CreateLayerFileJson("");
            var path = SETTINGS_FOLDERNAME + "/" + $"game{LAYERFILE_SUFFIX}";
            var textAsset = Resources.Load<TextAsset>(path);
            asset.m_layerJsonFile = textAsset;
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = asset;
        }

        private static void CreateLayerFileJson(string folderName)
        {
            if (!AssetDatabase.IsValidFolder(RESOURCES_PATH))
                AssetDatabase.CreateFolder("Assets", "Resources");

            string settingsPath = Path.Combine(RESOURCES_PATH, SETTINGS_FOLDERNAME);
            if (!AssetDatabase.IsValidFolder(settingsPath))
                AssetDatabase.CreateFolder(RESOURCES_PATH, SETTINGS_FOLDERNAME);

            /*string physLayersFolderPath = Path.Combine(settingsPath, PHYSICS_LAYERS_FOLDERNAME);
            if (!AssetDatabase.IsValidFolder(physLayersFolderPath))
                AssetDatabase.CreateFolder(settingsPath, PHYSICS_LAYERS_FOLDERNAME);*/

            /*string gameFolderPath = Path.Combine(physLayersFolderPath, folderName);
            if (!AssetDatabase.IsValidFolder(gameFolderPath))
                AssetDatabase.CreateFolder(physLayersFolderPath, folderName);*/

            string layerFileJsonPath = Path.Combine(settingsPath, "game" + LAYERFILE_SUFFIX + LAYERFILE_EXT);
            if (File.Exists(layerFileJsonPath))
            {
                Debug.Log("Layer file Json exists at " + layerFileJsonPath);
                return;
            }
            else
            {
                MakeLayerFile(layerFileJsonPath);
            }
        }
    }
}