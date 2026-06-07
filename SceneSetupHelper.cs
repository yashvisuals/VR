#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Editor utility. Run via menu: ExtinctZoo > Setup Scene.
/// Creates the XR Rig, Zone Manager, fade canvas, and 5 teleport anchors.
/// </summary>
public class SceneSetupHelper : MonoBehaviour
{
    [MenuItem("ExtinctZoo/Setup Scene")]
    static void SetupScene()
    {
        CreateXRRig();
        CreateZoneManager();
        CreateFadeCanvas();
        CreateTeleportAnchors();
        CreateEventSystem();
        Debug.Log("[ExtinctZoo] Scene setup complete. Assign audio clips and models in Inspector.");
    }

    static void CreateXRRig()
    {
        if (FindObjectOfType<XROrigin>() != null) return;

        var rigPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Packages/com.unity.xr.interaction.toolkit/Runtime/XROrigin.prefab");

        if (rigPrefab != null)
        {
            PrefabUtility.InstantiatePrefab(rigPrefab);
        }
        else
        {
            // Minimal manual rig
            var rig = new GameObject("XR Origin");
            var origin = rig.AddComponent<XROrigin>();

            var cameraOffset = new GameObject("Camera Offset");
            cameraOffset.transform.SetParent(rig.transform);

            var cam = new GameObject("Main Camera");
            cam.transform.SetParent(cameraOffset.transform);
            cam.AddComponent<Camera>().tag = "MainCamera";

            var left = new GameObject("LeftHand Controller");
            left.transform.SetParent(cameraOffset.transform);
            left.AddComponent<XRController>().controllerNode = UnityEngine.XR.XRNode.LeftHand;
            left.AddComponent<XRRayInteractor>();

            var right = new GameObject("RightHand Controller");
            right.transform.SetParent(cameraOffset.transform);
            right.AddComponent<XRController>().controllerNode = UnityEngine.XR.XRNode.RightHand;
            right.AddComponent<XRRayInteractor>();
        }
    }

    static void CreateZoneManager()
    {
        if (FindObjectOfType<ZoneTeleport>() != null) return;
        var go = new GameObject("ZoneManager");
        go.AddComponent<ZoneTeleport>();
        go.AddComponent<AudioSource>();
    }

    static void CreateFadeCanvas()
    {
        var fadeGO = new GameObject("FadeCanvas");
        var canvas = fadeGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        var cg = fadeGO.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        cg.blocksRaycasts = false;

        var bg = new GameObject("Background");
        bg.transform.SetParent(fadeGO.transform, false);
        var img = bg.AddComponent<UnityEngine.UI.Image>();
        img.color = Color.black;
        var rt = img.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    static void CreateTeleportAnchors()
    {
        string[] names = { "Hub_Anchor", "TRex_Anchor", "Mammoth_Anchor", "Dodo_Anchor", "SaberTooth_Anchor" };
        Vector3[] positions = {
            new Vector3(0, 0, 0),
            new Vector3(30, 0, 0),
            new Vector3(-30, 0, 0),
            new Vector3(0, 0, 30),
            new Vector3(0, 0, -30)
        };

        for (int i = 0; i < names.Length; i++)
        {
            if (GameObject.Find(names[i]) != null) continue;
            var go = new GameObject(names[i]);
            go.transform.position = positions[i];
            go.AddComponent<TeleportationAnchor>();
        }
    }

    static void CreateEventSystem()
    {
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() != null) return;
        var es = new GameObject("EventSystem");
        es.AddComponent<UnityEngine.EventSystems.EventSystem>();
        es.AddComponent<XRUIInputModule>();
    }
}
#endif
