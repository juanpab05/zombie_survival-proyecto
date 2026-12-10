using UnityEngine;

public enum ItemType
{
    Weapon,      // 1 = Machete
    Consumable,  // 2 = Curación
    CarPart,     // 3 = Piezas para arreglar el carro
    Misc         // 3 = Otros
}

[CreateAssetMenu(fileName = "NuevoItem", menuName = "Inventario/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public ItemType itemType;

    [Header("Si es Curación")]
    public float healAmount = 25f;

    [Header("Si es Arma")]
    public int weaponIndex = 0;
}