// FarmTile.cs
using UdonSharp;
using UnityEngine;

public class FarmTile : UdonSharpBehaviour
{
    [Header("References")]
    public GameManager gameManager;
    public GameObject currentPlantModel;

    [Header("Tile State")]
    public bool isPlanted = false;
    public PlantData currentPlant;
    public int currentStage = 0;
    public float plantTime;
    public float nextStageTime;

    public override void Interact()
    {
        if (!isPlanted)
        {
            // Попытка посадить растение
            gameManager.TryPlantSeed(this);
        }
        else
        {
            // Проверка готовности к сбору
            if (IsReadyForHarvest())
            {
                gameManager.HarvestPlant(this);
            }
        }
    }

    public void PlantSeed(PlantData plant)
    {
        currentPlant = plant;
        isPlanted = true;
        currentStage = 0;
        plantTime = Time.time;
        nextStageTime = plantTime + plant.growthStageTimes[0];

        // Показать начальную модель
        ShowGrowthModel(0);
    }

    private void Update()
    {
        if (isPlanted && currentStage < currentPlant.growthStageTimes.Length - 1)
        {
            if (Time.time >= nextStageTime)
            {
                GrowToNextStage();
            }
        }
    }

    private void GrowToNextStage()
    {
        currentStage++;
        ShowGrowthModel(currentStage);

        if (currentStage < currentPlant.growthStageTimes.Length - 1)
        {
            nextStageTime = Time.time + currentPlant.growthStageTimes[currentStage];
        }
    }

    private void ShowGrowthModel(int stage)
    {
        if (currentPlantModel != null)
            Destroy(currentPlantModel);

        currentPlantModel = Instantiate(
            currentPlant.growthModels[stage],
            transform.position,
            Quaternion.identity,
            transform
        );
    }

    public bool IsReadyForHarvest()
    {
        return isPlanted && currentStage >= currentPlant.growthStageTimes.Length - 1;
    }

    public void ResetTile()
    {
        isPlanted = false;
        currentPlant = null;
        currentStage = 0;
        if (currentPlantModel != null)
            Destroy(currentPlantModel);
    }
}