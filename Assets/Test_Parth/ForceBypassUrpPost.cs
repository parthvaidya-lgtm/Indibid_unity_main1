using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-10000)]
public class ForceBypassUrpPost : MonoBehaviour
{
    [Header("What to kill")]
    [Tooltip("Turn off post-processing flag on all cameras, always.")]
    public bool disableCameraPost = true;

    [Tooltip("Disable all Volume components (global and local).")]
    public bool disableAllVolumes = true;

    [Tooltip("Also force Quality level by name at runtime (optional).")]
    public string forceQualityLevelName = ""; // e.g. "Performant" or leave empty to skip

    private static bool _installed;

    void Awake()
    {
        if (_installed) { Destroy(this); return; }
        _installed = true;

        // Optional: force a quality tier (skips heavy High Fidelity setups).
        if (!string.IsNullOrEmpty(forceQualityLevelName))
        {
            var names = QualitySettings.names;
            for (int i = 0; i < names.Length; i++)
            {
                if (names[i] == forceQualityLevelName)
                {
                    QualitySettings.SetQualityLevel(i, true);
                    Debug.Log($"[ForceBypassUrpPost] Forced Quality: {forceQualityLevelName}");
                    break;
                }
            }
        }

        // Run now + on scene loads
        Apply();
        SceneManager.sceneLoaded += (_, __) => Apply();

        // Keep future cameras clean
        RenderPipelineManager.beginCameraRendering += (_, cam) =>
        {
            if (disableCameraPost) DisableCameraPost(cam);
        };
    }

    void OnDestroy()
    {
        RenderPipelineManager.beginCameraRendering -= (_, __) => { };
        SceneManager.sceneLoaded -= (_, __) => { };
        _installed = false;
    }

    private void Apply()
    {
        if (disableCameraPost)
        {
            foreach (var cam in Camera.allCameras) DisableCameraPost(cam);
        }

        if (disableAllVolumes)
        {
            var vols = FindObjectsOfType<Volume>(true);
            foreach (var v in vols)
            {
                if (v.enabled)
                {
                    v.enabled = false;           // hard off
                    // Alternative if you prefer not disabling component:
                    // v.weight = 0f;
                }
            }
            Debug.Log($"[ForceBypassUrpPost] Disabled {vols.Length} Volume(s).");
        }
    }

    private static void DisableCameraPost(Camera cam)
    {
        if (!cam) return;
        var uacd = cam.GetUniversalAdditionalCameraData();
        if (uacd != null && uacd.renderPostProcessing)
        {
            uacd.renderPostProcessing = false;
            // Also neuter stack overlays if any are trying to post-process
            uacd.SetRenderer(0); // ensure default renderer; avoids odd stacks
            Debug.Log($"[ForceBypassUrpPost] Post OFF on camera '{cam.name}'.");
        }
    }
}