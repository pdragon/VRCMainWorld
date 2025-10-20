// ItemData.cs - данные предмета
using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "FarmGame/ItemData")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public GameObject worldModel;
    public ItemType type;
}

public enum ItemType { Seed, Crop, Tool }

// PlantData.cs - данные растения
[CreateAssetMenu(fileName = "PlantData", menuName = "FarmGame/PlantData")]
public class PlantData : ScriptableObject
{
    public string plantName;
    public ItemData seedItem;
    public ItemData harvestItem;
    public float[] growthStageTimes; // Время для каждой стадии
    public GameObject[] growthModels; // 3D модели для стадий
    [Range(0, 1)] public float extraSeedChance = 0.3f;
}