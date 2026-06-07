using UnityEngine;

/// <summary>
/// Lightweight proximity detector used when AnimalInteraction isn't needed.
/// Turns the animal's head toward the player when within range.
/// </summary>
public class ProximityReaction : MonoBehaviour
{
    [Header("Head Look")]
    public Transform headBone;
    public float detectionRadius = 3f;
    public float lookSpeed = 3f;

    [Header("Optional Audio on Enter")]
    public AudioClip enterSound;
    private AudioSource audioSource;

    private Transform playerCamera;
    private bool playerInRange = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        var xrOrigin = FindObjectOfType<UnityEngine.XR.Interaction.Toolkit.XROrigin>();
        if (xrOrigin != null)
            playerCamera = xrOrigin.Camera.transform;
    }

    void Update()
    {
        if (playerCamera == null || headBone == null) return;

        float dist = Vector3.Distance(transform.position, playerCamera.position);
        bool inRange = dist <= detectionRadius;

        if (inRange && !playerInRange)
        {
            playerInRange = true;
            OnPlayerEnter();
        }
        else if (!inRange && playerInRange)
        {
            playerInRange = false;
        }

        if (playerInRange)
        {
            Vector3 targetDir = playerCamera.position - headBone.position;
            Quaternion targetRot = Quaternion.LookRotation(targetDir);
            headBone.rotation = Quaternion.Slerp(headBone.rotation, targetRot, Time.deltaTime * lookSpeed);
        }
    }

    void OnPlayerEnter()
    {
        if (enterSound != null && audioSource != null)
            audioSource.PlayOneShot(enterSound);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
        Gizmos.DrawSphere(transform.position, detectionRadius);
    }
}
