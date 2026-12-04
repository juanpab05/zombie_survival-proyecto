using UnityEngine;

public class ChangeWheel : MonoBehaviour, IInteractable
{
    //[Header("Ítem para el inventario (Hotbar)")]
    //public ItemData itemData;

    private string interactMessage = "Press E to replace wheel";
    private string hintMessage = "You need a wheel to replace this one";
    private string requiredItem = "wheel";
    private string animInteractionTrigger = "Pickup";
    private bool isItemInHand;
    private Transform objectInHand;
    private GameObject player;
    public GameObject GoodWheel;
    public GameObject BrokenWheel;
    private bool isFixed;
    public bool _isFixed => isFixed;
    private BoxCollider interactHitbox;

    public string getInteractText()
    {
        VerifyItemInHand(requiredItem);
        Debug.Log($"Item in hand: {isItemInHand}");
       
        string returnMessage = isItemInHand ? interactMessage : hintMessage; 
        return returnMessage;
    }

    public string getInteractAnimationTrigger()
    {
        VerifyItemInHand(requiredItem);
        string returnTrigger = isItemInHand ? animInteractionTrigger : "Confused";
        return returnTrigger;
    }

    public string getItemName()
    {
        return requiredItem;
    }

    public void Start()
    {
        interactHitbox = GetComponent<BoxCollider>();
        //player = GameObject.FindGameObjectWithTag("Player");
        player = PlayerManager.instance.Player;
        if (player == null)
        {
            Debug.LogWarning("No se encontró ningún objeto con el tag Player.");
            return;
        }
    }

    public void VerifyItemInHand(string name)
    {
        Transform[] children = player.GetComponentsInChildren<Transform>(true);
        foreach (Transform child in children)
        {
            if (child.CompareTag(name))
            {
                Debug.Log($"Child: {child.tag}");
                objectInHand = child;
                if (child.gameObject.activeSelf)
                {
                    isItemInHand = true;
                    return;
                } else
                {
                    isItemInHand = false;
                    return;
                }
            }
        }
        Debug.LogWarning($"No se encontró objeto inactivo con tag '{name}' bajo el Player.");
        return;
    }

    public void Interact(string name)
    {
        /*InventoryHotbar inventory = player.GetComponent<InventoryHotbar>();

        // 1. Si el objeto tiene un ItemData asignado, intenta meterlo en la barra
        if (inventory != null && itemData != null)
        {
            
            
            if (!inventory.AddItem(itemData))
            {
                Debug.Log("El inventario está lleno.");
                return; // Si la barra está llena, no destruye el objeto del suelo
            }

            Destroy(gameObject);
            return;
        }*/
        
        
        // 2. Respaldo original (por si algún objeto en la escena no tiene ItemData asignado)
        /*Transform[] children = player.GetComponentsInChildren<Transform>(true);
        foreach (Transform child in children)
        {
            if (child.CompareTag(name))
            {
                if (child.gameObject.activeSelf)
                {
                    child.gameObject.SetActive(false);
                    BrokenWheel.SetActive(false);
                    GoodWheel.SetActive(true);
                    Destroy(gameObject);
                    isFixed = true;
                    interactHitbox.enabled = false;
                    return; 
                }
            }
        }*/
        if (isItemInHand)
        {
            objectInHand.gameObject.SetActive(false);
            BrokenWheel.SetActive(false);
            GoodWheel.SetActive(true);
            isFixed = true;
            interactHitbox.enabled = false; 
        }
        return;     
    }
}
