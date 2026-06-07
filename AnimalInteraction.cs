using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

[RequireComponent(typeof(XRSimpleInteractable))]
public class AnimalInteraction : MonoBehaviour
{
    [Header("Animal Info")]
    public string animalName = "Unknown Animal";
    [TextArea(2, 5)]
    public string animalFact = "This animal lived millions of years ago.";
    public string secondFact = "It is now extinct.";

    [Header("Audio")]
    public AudioClip roarSound;
    private AudioSource audioSource;

    [Header("Animation")]
    public Animator animalAnimator;
    public string idleParam = "Idle";
    public string roarParam = "Roar";
    public string lookParam = "Look";

    [Header("Info Board")]
    public Canvas infoCanvas;
    public TextMeshProUGUI animalNameText;
    public TextMeshProUGUI animalFactText;

    [Header("Proximity")]
    public float proximityRadius = 3f;
    private Transform playerHead;
    private bool playerNear = false;

    private XRSimpleInteractable interactable;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        interactable = GetComponent<XRSimpleInteractable>();
        interactable.selectEntered.AddListener(OnSelect);

        if (infoCanvas != null)
            infoCanvas.gameObject.SetActive(false);

        var xrRig = FindObjectOfType<UnityEngine.XR.Interaction.Toolkit.XROrigin>();
        if (xrRig != null)
            playerHead = xrRig.Camera.transform;
    }

    void Update()
    {
        if (playerHead == null) return;

        float dist = Vector3.Distance(transform.position, playerHead.position);
        bool near = dist <= proximityRadius;

        if (near && !playerNear)
        {
            playerNear = true;
            OnPlayerNear();
        }
        else if (!near && playerNear)
        {
            playerNear = false;
            OnPlayerFar();
        }
    }

    void OnSelect(SelectEnterEventArgs args)
    {
        PlayRoarSound();
        ShowFact();
        TriggerRoarAnimation();
    }

    void PlayRoarSound()
    {
        if (roarSound != null && audioSource != null)
            audioSource.PlayOneShot(roarSound);
    }

    void ShowFact()
    {
        if (infoCanvas == null) return;
        infoCanvas.gameObject.SetActive(true);

        if (animalNameText != null) animalNameText.text = animalName;
        if (animalFactText != null) animalFactText.text = $"{animalFact}\n\n{secondFact}";

        StopAllCoroutines();
        StartCoroutine(HideInfoAfterDelay(6f));
    }

    void TriggerRoarAnimation()
    {
        if (animalAnimator != null && !string.IsNullOrEmpty(roarParam))
            animalAnimator.SetTrigger(roarParam);
    }

    void OnPlayerNear()
    {
        if (animalAnimator != null && !string.IsNullOrEmpty(lookParam))
            animalAnimator.SetBool(lookParam, true);
    }

    void OnPlayerFar()
    {
        if (animalAnimator != null && !string.IsNullOrEmpty(lookParam))
            animalAnimator.SetBool(lookParam, false);
    }

    IEnumerator HideInfoAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (infoCanvas != null)
            infoCanvas.gameObject.SetActive(false);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, proximityRadius);
    }
}
