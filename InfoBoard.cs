using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

/// <summary>
/// Standalone info board that can be placed in each zone.
/// The player points and clicks to toggle the display panel.
/// </summary>
[RequireComponent(typeof(XRSimpleInteractable))]
public class InfoBoard : MonoBehaviour
{
    [Header("Content")]
    public string title = "Animal Name";
    [TextArea(2, 6)]
    public string bodyText = "Facts about this animal go here.";
    public Sprite animalImage;

    [Header("UI References")]
    public GameObject displayPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI bodyTextUI;
    public UnityEngine.UI.Image imageUI;

    [Header("Billboard")]
    public bool facePlayer = true;
    private Transform playerCamera;

    private bool isOpen = false;

    void Start()
    {
        var interactable = GetComponent<XRSimpleInteractable>();
        interactable.selectEntered.AddListener(OnBoardSelected);

        if (displayPanel != null)
            displayPanel.SetActive(false);

        var xrOrigin = FindObjectOfType<UnityEngine.XR.Interaction.Toolkit.XROrigin>();
        if (xrOrigin != null)
            playerCamera = xrOrigin.Camera.transform;
    }

    void Update()
    {
        if (facePlayer && playerCamera != null && isOpen)
        {
            Vector3 dir = playerCamera.position - transform.position;
            dir.y = 0;
            if (dir != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(-dir);
        }
    }

    void OnBoardSelected(SelectEnterEventArgs args)
    {
        isOpen = !isOpen;

        if (displayPanel != null)
        {
            displayPanel.SetActive(isOpen);
            if (isOpen) PopulateUI();
        }
    }

    void PopulateUI()
    {
        if (titleText != null) titleText.text = title;
        if (bodyTextUI != null) bodyTextUI.text = bodyText;
        if (imageUI != null && animalImage != null) imageUI.sprite = animalImage;
    }
}
