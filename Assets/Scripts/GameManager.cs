// GameManager.cs
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

public class GameManager : UdonSharpBehaviour
{
    [Header("Game Data")]
    public PlantData[] availablePlants;
    public FarmTile[] farmTiles;

    [Header("Player References")]
    public PlayerInventory playerInventory;
    public ItemData defaultSeed; // Семя по умолчанию для тестирования

    [Header("UI")]
    public GameObject growthProgressUI;

    public void Start()
    {
        // Дать игроку стартовые семена для теста
        playerInventory.AddItem(defaultSeed, 5);
    }

    public void TryPlantSeed(FarmTile tile)
    {
        ItemData selectedItem = playerInventory.GetSelectedItem();

        if (selectedItem != null && selectedItem.type == ItemType.Seed)
        {
            // Найти PlantData по seedItem
            PlantData plantToGrow = FindPlantBySeed(selectedItem);

            if (plantToGrow != null && playerInventory.RemoveItem(selectedItem, 1))
            {
                tile.PlantSeed(plantToGrow);
            }
        }
    }

    public void HarvestPlant(FarmTile tile)
    {
        if (tile.IsReadyForHarvest())
        {
            // Добавить урожай в инвентарь
            playerInventory.AddItem(tile.currentPlant.harvestItem, 1);

            // Шанс получить дополнительное семя
            if (Random.Range(0f, 1f) <= tile.currentPlant.extraSeedChance)
            {
                playerInventory.AddItem(tile.currentPlant.seedItem, 1);
            }

            tile.ResetTile();
        }
    }

    private PlantData FindPlantBySeed(ItemData seedItem)
    {
        foreach (PlantData plant in availablePlants)
        {
            if (plant.seedItem == seedItem)
                return plant;
        }
        return null;
    }
}