using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.UI;

/// <summary>
/// The central hub map board. Four buttons, one per zone.
/// Attach to the map board Canvas in the Welcome Hub.
/// </summary>
public class ZoneMapBoard : MonoBehaviour
{
    public ZoneTeleport zoneManager;

    [Header("Zone Buttons (assign in Inspector)")]
    public Button hubButton;
    public Button tRexButton;
    public Button mammothButton;
    public Button dodoButton;
    public Button saberToothButton;

    void Start()
    {
        hubButton?.onClick.AddListener(() => zoneManager.TeleportToZone(0));
        tRexButton?.onClick.AddListener(() => zoneManager.TeleportToZone(1));
        mammothButton?.onClick.AddListener(() => zoneManager.TeleportToZone(2));
        dodoButton?.onClick.AddListener(() => zoneManager.TeleportToZone(3));
        saberToothButton?.onClick.AddListener(() => zoneManager.TeleportToZone(4));
    }
}
