using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

/// <summary>
/// Fossil prop that can be grabbed and inspected.
/// Shows a fact popup while held. Attach alongside XRGrabInteractable.
/// </summary>
[RequireComponent(typeof(XRGrabInteractable))]
public class FossilGrabInteractable : MonoBehaviour
{
    [Header("Fossil Info")]
    public string fossilName = "Fossil Fragment";
    [TextArea(2, 4)]
    public string fossilFact = "This fossil is 65 million years old.";

    [Header("UI")]
    public Canvas infoCanvas;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI factText;

    [Header("Highlight")]
    public Renderer fossilRenderer;
    public Color highlightColor = new Color(1f, 0.85f, 0.3f);
    private Color originalColor;
    private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

    private XRGrabInteractable grabInteractable;

    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
        grabInteractable.hoverEntered.AddListener(OnHoverEnter);
        grabInteractable.hoverExited.AddListener(OnHoverExit);

        if (infoCanvas != null)
            infoCanvas.gameObject.SetActive(false);

        if (fossilRenderer != null)
            originalColor = fossilRenderer.material.color;
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        if (infoCanvas != null)
        {
            infoCanvas.gameObject.SetActive(true);
            if (nameText != null) nameText.text = fossilName;
            if (factText != null) factText.text = fossilFact;
        }
    }

    void OnRelease(SelectExitEventArgs args)
    {
        if (infoCanvas != null)
            infoCanvas.gameObject.SetActive(false);
    }

    void OnHoverEnter(HoverEnterEventArgs args)
    {
        if (fossilRenderer != null)
            fossilRenderer.material.color = highlightColor;
    }

    void OnHoverExit(HoverExitEventArgs args)
    {
        if (fossilRenderer != null)
            fossilRenderer.material.color = originalColor;
    }
}
