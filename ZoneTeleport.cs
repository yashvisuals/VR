using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

/// <summary>
/// Manages the 4 zoo zones and the central hub.
/// Attach to an empty GameObject called "ZoneManager" in the scene.
/// </summary>
public class ZoneTeleport : MonoBehaviour
{
    [System.Serializable]
    public class ZoneData
    {
        public string zoneName;
        public Transform teleportAnchor;
        public AudioClip ambientSound;
        public Light zoneLight;
        public Color skyboxTint = Color.white;
    }

    [Header("Zones")]
    public ZoneData[] zones = new ZoneData[5]; // 0=Hub, 1=TRex, 2=Mammoth, 3=Dodo, 4=SaberTooth

    [Header("Transition")]
    public float fadeDuration = 0.4f;
    public CanvasGroup fadeCanvas;

    [Header("Audio")]
    public AudioSource ambientSource;

    private int currentZone = 0;

    void Start()
    {
        if (ambientSource == null)
            ambientSource = gameObject.AddComponent<AudioSource>();

        ambientSource.loop = true;
        ambientSource.spatialBlend = 0f;

        PlayAmbientForZone(currentZone);
    }

    public void TeleportToZone(int zoneIndex)
    {
        if (zoneIndex < 0 || zoneIndex >= zones.Length) return;
        StartCoroutine(TeleportRoutine(zoneIndex));
    }

    IEnumerator TeleportRoutine(int zoneIndex)
    {
        yield return StartCoroutine(Fade(0f, 1f));

        var xrOrigin = FindObjectOfType<UnityEngine.XR.Interaction.Toolkit.XROrigin>();
        if (xrOrigin != null && zones[zoneIndex].teleportAnchor != null)
        {
            xrOrigin.transform.position = zones[zoneIndex].teleportAnchor.position;
            xrOrigin.transform.rotation = zones[zoneIndex].teleportAnchor.rotation;
        }

        currentZone = zoneIndex;
        PlayAmbientForZone(zoneIndex);

        yield return new WaitForSeconds(0.1f);
        yield return StartCoroutine(Fade(1f, 0f));
    }

    void PlayAmbientForZone(int zoneIndex)
    {
        if (ambientSource == null) return;
        var clip = zones[zoneIndex].ambientSound;
        if (clip != null && ambientSource.clip != clip)
        {
            ambientSource.clip = clip;
            ambientSource.Play();
        }
    }

    IEnumerator Fade(float from, float to)
    {
        if (fadeCanvas == null) yield break;

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadeCanvas.alpha = Mathf.Lerp(from, to, elapsed / fadeDuration);
            yield return null;
        }
        fadeCanvas.alpha = to;
    }
}
