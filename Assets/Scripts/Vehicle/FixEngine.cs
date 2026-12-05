using System.Xml;
using UnityEngine;

public class FixEngine : MonoBehaviour, IInteractable
{
    //[Header("Ítem para el inventario (Hotbar)")]
    //public ItemData itemData;
    public GameObject engineSmoke;
    public GameObject carHood;
    private string interactMessage = "Press E to fix the engine";
    private string hintMessage = "You need a wrench to fix this engine";
    private string requiredItem = "wrench";
    private string animInteractionTrigger = "Pickup";
    private bool isItemInHand;
    private Transform objectInHand;
    private GameObject player;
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


    public void Interact(string tag)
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
        

        if (isItemInHand)
        {
            objectInHand.gameObject.SetActive(false);
            engineSmoke.SetActive(false);
            carHood.transform.Rotate(5, 0, 0, Space.Self);
            isFixed = true;
            interactHitbox.enabled = false; 
        }
        return;     
    }
}
