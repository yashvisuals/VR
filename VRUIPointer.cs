using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.EventSystems;

/// <summary>
/// Ensures UI Canvases in World Space can receive XR ray-cast events.
/// Attach this to each World Space Canvas that needs pointer interaction.
/// Requires an XRUIInputModule on the EventSystem.
/// </summary>
[RequireComponent(typeof(Canvas))]
public class VRUIPointer : MonoBehaviour
{
    void Awake()
    {
        var canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        // XR UI Input Module handles the rest automatically —
        // just ensure a GraphicRaycaster is present.
        if (GetComponent<UnityEngine.UI.GraphicRaycaster>() == null)
            gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();
    }
}
