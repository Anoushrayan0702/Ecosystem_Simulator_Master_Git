using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Species", menuName = "Templates/SpeciesTemplate")]
public class SpeciesTemplate: ScriptableObject{
    [Header("Basic Properties")]
    public int speciesID;
    public string speciesName;
    public GameObject prefab;

    [Header("Size and color")]
    public Color bodyCol;
    public float sizeMultiplier;

    [Header("Fundamental Qualities")]
    public float MaxEnergy;
    public float MaxHealth;
    public float baseMetabolism;
    public float MaxAge;

    [Header("Food")]
    public float MaxFood;
    public float FoodConversionEfficiency;
    public float FeedingRate;
    public List<int> preferredFoodIDs;

    [Header("Attack")]
    public float AttackPower;
    public float AttackCooldown;

    [Header("Water")]
    public float MaxWaterSatisfaction;
    public float DrinkingRate;
    public float WaterUseRate;

    [Header("Movement")]
    public float AccelerationPower;
    public float LinearDrag;
    public float movementEnergyCost;
    public float TurnPower;
    public float RotationalDrag;
    public TerrainType preferredTerrain;
    
    [Header("Perception")]
    public float PerceptionRange;
    public float FeedingRange;
    public float fieldOfView;
    public int numOfRays;   

    [Header("Reproduction")]
    public float matingCooldown;
    public float matingRange;

    [Header("Mutation")]
    public float mutationRateNN = 0.005f;
    public float mutationAmountNN = 0.0005f;
    public float learnRate = 0.001f;

    [Header("Neural Network")]
    public int[] hiddenLayers = {8};
    public int outputCount = 7;
}
