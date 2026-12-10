using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class InventoryHotbar : MonoBehaviour
{
    [Header("Slots (5 espacios estilo Minecraft)")]
    public ItemData[] slots = new ItemData[5];
    public int selectedIndex = 0;

    [Header("Referencias UI del Canvas")]
    public Image[] slotFrames;
    public Image[] slotIcons;
    public Color unselectedColor = new Color(0.15f, 0.15f, 0.15f, 0.75f);
    public Color selectedColor = new Color(1f, 0.85f, 0.2f, 1f);

    [Header("Referencias del Jugador y Armas")]
    public HealthSystem healthSystem;
    public GameObject[] weaponModels;
    public float healModelDuration = 2f;
    public ParticleSystem healTornadoEffect;

    [Header("Parámetro del Animator")]
    public string weaponAnimatorParam = "weapon";

    private Animator anim;
    private Coroutine healVisualCoroutine;

    private void Start()
    {
        if (healthSystem == null)
            healthSystem = GetComponent<HealthSystem>();

        anim = GetComponentInChildren<Animator>();

        UpdateHotbarUI();
        UpdateHandVisuals();
        UpdateAnimatorWeaponState();
    }

    private void Update()
    {
        HandleSelectionInput();
        HandleUseItemInput();
    }

    private void HandleSelectionInput()
    {
        if (Keyboard.current == null) return;

        // Los números 1 al 5 seleccionan cada posición del menú
        if (Keyboard.current.digit1Key.wasPressedThisFrame) SelectSlot(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) SelectSlot(1);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) SelectSlot(2);
        if (Keyboard.current.digit4Key.wasPressedThisFrame) SelectSlot(3);
        if (Keyboard.current.digit5Key.wasPressedThisFrame) SelectSlot(4);
    }

    public void SelectSlot(int index)
    {
        if (index < 0 || index >= slots.Length) return;
        selectedIndex = index;
        UpdateHotbarUI();
        UpdateHandVisuals();
        UpdateAnimatorWeaponState();
    }

    private void HandleUseItemInput()
    {
        if (Keyboard.current == null) return;

        // La tecla H consume la curación seleccionada
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            ItemData current = slots[selectedIndex];
            if (current != null && current.itemType == ItemType.Consumable)
            {
                HealPlayer(current);
            }
        }
    }

    private void HealPlayer(ItemData item)
    {
        if (healthSystem == null || healthSystem.IsDead) return;

        if (anim != null)
            anim.SetTrigger("Heal");

        if (healTornadoEffect != null)
            healTornadoEffect.Play();

        healthSystem.Heal(item.healAmount);

        if (item.weaponIndex >= 0 && item.weaponIndex < weaponModels.Length && weaponModels[item.weaponIndex] != null)
        {
            if (healVisualCoroutine != null)
                StopCoroutine(healVisualCoroutine);

            healVisualCoroutine = StartCoroutine(ShowHealItemTemporarily(item.weaponIndex));
        }

        slots[selectedIndex] = null;
        UpdateHotbarUI();
        UpdateHandVisuals();
        UpdateAnimatorWeaponState();
    }

    private IEnumerator ShowHealItemTemporarily(int modelIndex)
    {
        for (int i = 0; i < weaponModels.Length; i++)
        {
            if (weaponModels[i] != null)
                weaponModels[i].SetActive(false);
        }

        weaponModels[modelIndex].SetActive(true);
        yield return new WaitForSeconds(healModelDuration);
        weaponModels[modelIndex].SetActive(false);

        UpdateHandVisuals();
        healVisualCoroutine = null;
    }

    public bool AddItem(ItemData newItem)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = newItem;
                UpdateHotbarUI();
                UpdateHandVisuals();
                UpdateAnimatorWeaponState();
                return true;
            }
        }
        return false;
    }

    // 0 = Desarmado, 1 = Machete, 2 = Curación, 3 = Piezas del carro / Otros
    public void UpdateAnimatorWeaponState()
    {
        if (anim == null || string.IsNullOrEmpty(weaponAnimatorParam)) return;

        ItemData current = slots[selectedIndex];
        int weaponState = 0;

        if (current != null)
        {
            switch (current.itemType)
            {
                case ItemType.Weapon:
                    weaponState = 1;
                    break;
                case ItemType.Consumable:
                    weaponState = 2;
                    break;
                case ItemType.CarPart:
                case ItemType.Misc:
                    weaponState = 3;
                    break;
            }
        }

        anim.SetInteger(weaponAnimatorParam, weaponState);
    }

    private void UpdateHandVisuals()
    {
        ItemData current = slots[selectedIndex];

        for (int i = 0; i < weaponModels.Length; i++)
        {
            if (weaponModels[i] != null)
                weaponModels[i].SetActive(false);
        }

        if (current != null && (current.itemType == ItemType.Weapon || current.itemType == ItemType.CarPart || current.itemType == ItemType.Misc))
        {
            if (current.weaponIndex >= 0 && current.weaponIndex < weaponModels.Length)
            {
                if (weaponModels[current.weaponIndex] != null)
                    weaponModels[current.weaponIndex].SetActive(true);
            }
        }
    }

    public void UpdateHotbarUI()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (i < slotFrames.Length && slotFrames[i] != null)
                slotFrames[i].color = (i == selectedIndex) ? selectedColor : unselectedColor;

            if (i < slotIcons.Length && slotIcons[i] != null)
            {
                if (slots[i] != null && slots[i].icon != null)
                {
                    slotIcons[i].sprite = slots[i].icon;
                    slotIcons[i].enabled = true;
                }
                else
                {
                    slotIcons[i].sprite = null;
                    slotIcons[i].enabled = false;
                }
            }
        }
    }
}