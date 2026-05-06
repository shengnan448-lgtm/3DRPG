using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum ItemType
{
    Usable, Equippable,Arror
}
[CreateAssetMenu(menuName = "Inventory/Item_SO")]
public class Item_SO : ScriptableObject
{
    public string itemName;
    public CharacterAttack_SO characterAttck_SO;
    public ItemType itemType;
    public Sprite image;
    public UsefulItem_SO usefulItem_SO;
    public GameObject itemPrefab;
    [Header("数量")]
    public int amount;
    [Header("是否可装备")]
    public bool isStackable;
    [TextArea]
    public string description;
    public AnimatorOverrideController animator;
}
