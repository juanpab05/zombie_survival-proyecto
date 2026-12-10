using UnityEngine;
using UnityEngine.Playables;

public class EndLevel : MonoBehaviour, IInteractable
{
    private string interactMessage = "Press E to escape in the car (END LEVEL)";
    private string hintMessage = "You havent fixed all of the car";
    private string animInteractionTrigger = "OpenDoor";
    private BoxCollider doorHitbox;
    public GameObject endLevelCutscene;
    public GameObject wheelInteract;
    private ChangeWheel wheelScript;
    public GameObject engineInteract;
    private FixEngine engineScript;
    public GameObject tankInteract;
    private FillTank tankScript;

    public bool isCarFixed = false;
    public bool isWheelFixed = false;
    public bool isEngineFixed = false;
    public bool isTankFilled = false;
    

    public string getInteractText()
    {
        CheckCarStatus();
        string returnMessage = isCarFixed? interactMessage : hintMessage;
        return returnMessage;
    }

    public string getInteractAnimationTrigger()
    {
        CheckCarStatus();
        string returnTrigger = isCarFixed? animInteractionTrigger : "Confused";
        return returnTrigger;
    }

    public string getItemName()
    {
        return "null";
    }

    public float getAnimationDuration()
    {
        return 0f;
    }

    private void CheckCarStatus()
    {
        isWheelFixed = wheelScript._isFixed;
        isEngineFixed = engineScript._isFixed;
        isTankFilled = tankScript._isFixed;

        if (isWheelFixed && isEngineFixed && isTankFilled)
        {
            isCarFixed = true;
            doorHitbox.enabled = true;
        }
        return;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        doorHitbox = GetComponent<BoxCollider>();
        wheelScript = wheelInteract != null ? wheelInteract.GetComponent<ChangeWheel>() : null;
        engineScript = engineInteract != null ? engineInteract.GetComponent<FixEngine>() : null;
        tankScript = tankInteract != null ? tankInteract.GetComponent<FillTank>() : null;

        bool isConfigured = true;
        if (doorHitbox == null)
        {
            Debug.LogError("EndLevel requires a BoxCollider on the same GameObject.", this);
            isConfigured = false;
        }
        if (wheelScript == null)
        {
            Debug.LogError("Assign Wheel Interact to a GameObject with a ChangeWheel component.", this);
            isConfigured = false;
        }
        if (engineScript == null)
        {
            Debug.LogError("Assign Engine Interact to a GameObject with a FixEngine component.", this);
            isConfigured = false;
        }
        if (tankScript == null)
        {
            Debug.LogError("Assign Tank Interact to a GameObject with a FillTank component.", this);
            isConfigured = false;
        }

        if (!isConfigured)
        {
            enabled = false;
        }
    }

    public void Interact(string tag)
    {
        if (isCarFixed)
        {
           Debug.Log("Interactuar con puerta del carro");
           doorHitbox.enabled = false;
           endLevelCutscene.SetActive(true);
        }
        return;
    }
}
