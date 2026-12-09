
using UnityEngine;
using TMPro;
using System.Collections;
using StarterAssets;

interface IInteractable
{
    public void Interact(string tag);
    public string getInteractText();
    public string getInteractAnimationTrigger();
    public string getItemName();
    public float getAnimationDuration();

}

public class Interactor : MonoBehaviour, IPickupState
{
    public TMP_Text InteractionPrompt;
    private Animator anim;
    private bool isPickingUp;
    private IInteractable currentInteractable;
    private string currentInteractableName;

    private string animInteractTrigger;

    private float animDuration;

    private bool _isPickingUp;

    public bool IsPickingUp => _isPickingUp;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        _isPickingUp = false;
        SetPromptVisible(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && currentInteractable != null && !isPickingUp)
        {
            if (animInteractTrigger != "OpenDoor")
            {
               _isPickingUp = true; 
            }
            anim.SetTrigger(animInteractTrigger);
            StartCoroutine(CompletePickup(currentInteractable, currentInteractableName));
            currentInteractable = null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        IInteractable interactable = other.GetComponentInParent<IInteractable>();
        if (interactable != null)
        {
            currentInteractable = interactable;
            currentInteractableName = interactable.getItemName();

            animInteractTrigger = interactable.getInteractAnimationTrigger();
            animDuration = interactable.getAnimationDuration();
            if (animDuration == 0f)
            {
                animDuration = 0.7f;
            }
            SetPromptVisible(true);
            if (InteractionPrompt != null)
            {
                //InteractionPrompt.text = $"Press E to pickup {currentInteractableName}";
                InteractionPrompt.text = interactable.getInteractText();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        IInteractable interactable = other.GetComponentInParent<IInteractable>();
        if (interactable != null &&
            interactable.Equals(currentInteractable))
        {
            currentInteractable = null;
            currentInteractableName = null;
            SetPromptVisible(false);
        }
    }

    private void SetPromptVisible(bool visible)
    {
        if (InteractionPrompt != null)
        {
            InteractionPrompt.gameObject.SetActive(visible);
        }
    }

    private IEnumerator CompletePickup(IInteractable interactObj, string hitName)
    {
        //isPickingUp = true;
        SetPromptVisible(false);

        yield return new WaitForSeconds(0.5f);

        interactObj.Interact(hitName);
        //anim.SetInteger("Melee_w", 1);
        yield return new WaitForSeconds(animDuration);
        _isPickingUp = false;
    }
}
