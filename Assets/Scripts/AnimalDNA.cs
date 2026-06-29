using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct AnimalDNA
{
    //Size and color
    public Color bodyCol;
    public float sizeMultiplier;

    //Fundamental Qualities
    public float MaxEnergy;
    public float MaxHealth;
    public float baseMetabolism;
    public float MaxAge;

    //Food
    public float MaxFood;
    public float FoodConversionEfficiency;
    public float FeedingRate;

    //Attack
    public float AttackPower;
    public float AttackCooldown;

    //Water
    public float MaxWaterSatisfaction;
    public float DrinkingRate;
    public float WaterUseRate;

    //Movement
    public float AccelerationPower;
    public float LinearDrag;
    public float movementEnergyCost;
    public float TurnPower;
    public float RotationalDrag;
    //Perception
    public float PerceptionRange;
    public float FeedingRange;
    public float fieldOfView;
    public int numOfRays;   

    //Reproduction
    public float matingCooldown;
    public float matingRange;

    //Mutation
    public float mutationRateNN;
    public float mutationAmountNN;
    public float learnRate;

    //Neural Network
    public int[] hiddenLayers;
    public int outputCount;

    public AnimalDNA(SpeciesTemplate template){
        //Appearance
        bodyCol = template.bodyCol;
        sizeMultiplier = template.sizeMultiplier;

        //Fundamental Qualities
        MaxEnergy = template.MaxEnergy;
        MaxHealth = template.MaxHealth;
        baseMetabolism = template.baseMetabolism;
        MaxAge = template.MaxAge;

        //Food
        MaxFood = template.MaxFood;
        FoodConversionEfficiency = template.FoodConversionEfficiency;
        FeedingRate = template.FeedingRate;

        //Attack
        AttackPower = template.AttackPower;
        AttackCooldown = template.AttackCooldown;

        //Water
        MaxWaterSatisfaction = template.MaxWaterSatisfaction;
        DrinkingRate = template.DrinkingRate;
        WaterUseRate = template.WaterUseRate;

        //Movement
        AccelerationPower = template.AccelerationPower;
        LinearDrag = template.LinearDrag;
        movementEnergyCost = template.movementEnergyCost;
        TurnPower = template.TurnPower;
        RotationalDrag = template.RotationalDrag;

        //Perception
        PerceptionRange = template.PerceptionRange;
        FeedingRange = template.FeedingRange;
        fieldOfView = template.fieldOfView;
        numOfRays = template.numOfRays;   

        //Reproduction
        matingCooldown = template.matingCooldown;
        matingRange = template.matingRange;

        //Mutation
        mutationRateNN = template.mutationRateNN;
        mutationAmountNN = template.mutationAmountNN;
        learnRate = template.learnRate;

        //Neural Network
        hiddenLayers = (int[])template.hiddenLayers.Clone();
        outputCount = template.outputCount;
    }

    public AnimalDNA(AnimalDNA dna1, AnimalDNA dna2){
        //Appearance
        bodyCol = (Random.value < 0.5f)? dna1.bodyCol:dna2.bodyCol;
        sizeMultiplier = (Random.value < 0.5f)? dna1.sizeMultiplier:dna2.sizeMultiplier;

        //Fundamental Qualities
        MaxEnergy = (Random.value < 0.5f)? dna1.MaxEnergy:dna2.MaxEnergy;
        MaxHealth = (Random.value < 0.5f)? dna1.MaxHealth:dna2.MaxHealth;
        baseMetabolism = (Random.value < 0.5f)? dna1.baseMetabolism:dna2.baseMetabolism;
        MaxAge = (Random.value < 0.5f)? dna1.MaxAge:dna2.MaxAge;

        //Food
        MaxFood = (Random.value < 0.5f)? dna1.MaxFood:dna2.MaxFood;
        FoodConversionEfficiency = (Random.value < 0.5f)? dna1.FoodConversionEfficiency:dna2.FoodConversionEfficiency;
        FeedingRate = (Random.value < 0.5f)? dna1.FeedingRate:dna2.FeedingRate;

        //Attack
        AttackPower = (Random.value < 0.5f)? dna1.AttackPower:dna2.AttackPower;
        AttackCooldown = (Random.value < 0.5f)? dna1.AttackCooldown:dna2.AttackCooldown;

        //Water
        MaxWaterSatisfaction = (Random.value < 0.5f)? dna1.MaxWaterSatisfaction:dna2.MaxWaterSatisfaction;
        DrinkingRate = (Random.value < 0.5f)? dna1.DrinkingRate:dna2.DrinkingRate;
        WaterUseRate = (Random.value < 0.5f)? dna1.WaterUseRate:dna2.WaterUseRate;

        //Movement
        AccelerationPower = (Random.value < 0.5f)? dna1.AccelerationPower:dna2.AccelerationPower;
        LinearDrag = (Random.value < 0.5f)? dna1.LinearDrag:dna2.LinearDrag;
        movementEnergyCost = (Random.value < 0.5f)? dna1.movementEnergyCost:dna2.movementEnergyCost;
        TurnPower = (Random.value < 0.5f)? dna1.TurnPower:dna2.TurnPower;
        RotationalDrag = (Random.value < 0.5f)? dna1.RotationalDrag:dna2.RotationalDrag;
        //Perception
        PerceptionRange = (Random.value < 0.5f)? dna1.PerceptionRange:dna2.PerceptionRange;
        FeedingRange = (Random.value < 0.5f)? dna1.FeedingRange:dna2.FeedingRange;
        fieldOfView = (Random.value < 0.5f)? dna1.fieldOfView:dna2.fieldOfView;
        numOfRays = (Random.value < 0.5f)? dna1.numOfRays:dna2.numOfRays;   

        //Reproduction
        matingCooldown = (Random.value < 0.5f)? dna1.matingCooldown:dna2.matingCooldown;
        matingRange = (Random.value < 0.5f)? dna1.matingRange:dna2.matingRange;

        //Mutation
        mutationRateNN = (Random.value < 0.5f)? dna1.mutationRateNN:dna2.mutationRateNN;
        mutationAmountNN = (Random.value < 0.5f)? dna1.mutationAmountNN:dna2.mutationAmountNN;
        learnRate = (Random.value < 0.5f)? dna1.learnRate:dna2.learnRate;

        //Neural Network
        hiddenLayers = (Random.value < 0.5f)? (int[])dna1.hiddenLayers.Clone():(int[])dna2.hiddenLayers.Clone();
        outputCount = (Random.value < 0.5f)? dna1.outputCount:dna2.outputCount;
    }

    public void Mutate(float rate, float amount){
        amount = Mathf.Min(1.0f,amount);
        //Appearance
        float r = bodyCol.r;
        float g = bodyCol.g;
        float b = bodyCol.b;

        r = (Random.value > rate)? r: Mathf.Clamp01(r + Random.Range(-amount,amount));
        g = (Random.value > rate)? g: Mathf.Clamp01(g + Random.Range(-amount,amount));
        b = (Random.value > rate)? b: Mathf.Clamp01(b + Random.Range(-amount,amount));

        bodyCol = new Color(r,g,b);
        sizeMultiplier = (Random.value > rate)? sizeMultiplier: sizeMultiplier + Random.Range(-amount,amount)*sizeMultiplier;

        //Fundamental Qualities
        MaxEnergy = (Random.value > rate)? MaxEnergy: Mathf.Max(1f,MaxEnergy + Random.Range(-amount,amount)*MaxEnergy);
        MaxHealth = (Random.value > rate)? MaxHealth: Mathf.Max(1f,MaxHealth + Random.Range(-amount,amount)*MaxHealth);
        baseMetabolism = (Random.value > rate)? baseMetabolism: Mathf.Max(0.01f, baseMetabolism + Random.Range(-amount,amount)*baseMetabolism);
        MaxAge = (Random.value > rate)? MaxAge: Mathf.Max(10,MaxAge + Random.Range(-amount,amount)*MaxAge);

        //Food
        MaxFood = (Random.value > rate)? MaxFood: Mathf.Max(1f,MaxFood + Random.Range(-amount,amount)*MaxFood);
        FoodConversionEfficiency = (Random.value > rate)? FoodConversionEfficiency: Mathf.Max(0.05f, FoodConversionEfficiency + Random.Range(-amount,amount)*FoodConversionEfficiency);
        FeedingRate = (Random.value > rate)? FeedingRate: Mathf.Max(1f, FeedingRate + Random.Range(-amount,amount)*FeedingRate);

        //Attack
        AttackPower = (Random.value > rate)? AttackPower: Mathf.Max(0f, AttackPower + Random.Range(-amount, amount)*AttackPower);
        AttackCooldown = (Random.value > rate)? AttackCooldown: Mathf.Max(1f, AttackCooldown + Random.Range(-amount, amount)*AttackCooldown);

        //Water
        MaxWaterSatisfaction = (Random.value > rate)? MaxWaterSatisfaction: Mathf.Max(1f,MaxWaterSatisfaction + Random.Range(-amount,amount)*MaxWaterSatisfaction);
        DrinkingRate = (Random.value > rate)? DrinkingRate: Mathf.Max(1f,DrinkingRate + Random.Range(-amount,amount)*DrinkingRate);
        WaterUseRate = (Random.value > rate)? WaterUseRate: Mathf.Max(0.01f,WaterUseRate + Random.Range(-amount,amount)*WaterUseRate);

        //Movement
        AccelerationPower = (Random.value > rate)? AccelerationPower: Mathf.Max(0.1f,AccelerationPower + Random.Range(-amount,amount)*AccelerationPower);
        LinearDrag = (Random.value > rate)? LinearDrag: Mathf.Max(0.1f,LinearDrag + Random.Range(-amount,amount)*LinearDrag);
        movementEnergyCost = (Random.value > rate)? movementEnergyCost: Mathf.Max(0.01f, movementEnergyCost + Random.Range(-amount,amount)*movementEnergyCost);
        TurnPower = (Random.value > rate)? TurnPower: Mathf.Max(0.1f, TurnPower + Random.Range(-amount,amount)*TurnPower);
        RotationalDrag = (Random.value > rate)? RotationalDrag: Mathf.Max(0.1f,RotationalDrag + Random.Range(-amount,amount)*RotationalDrag);

        //Perception
        PerceptionRange = (Random.value > rate)? PerceptionRange: Mathf.Max(1f,PerceptionRange + Random.Range(-amount,amount)*PerceptionRange);
        FeedingRange = (Random.value > rate)? FeedingRange: Mathf.Max(0.1f,FeedingRange + Random.Range(-amount,amount)*FeedingRange);
        fieldOfView = (Random.value > rate)? fieldOfView: Mathf.Min(360,Mathf.Max(10,fieldOfView + Random.Range(-amount,amount)*fieldOfView));
        numOfRays = (Random.value > rate)? numOfRays: Mathf.Min(15,Mathf.Max(3,numOfRays + Mathf.FloorToInt(Random.Range(-amount,amount)*numOfRays)));   

        //Reproduction
        matingCooldown = (Random.value > rate)? matingCooldown: Mathf.Max(1f,matingCooldown + Random.Range(-amount,amount)*matingCooldown);
        matingRange = (Random.value > rate)? matingRange: Mathf.Max(0.01f,matingRange + Random.Range(-amount,amount)*matingRange);

        //Mutation
        mutationRateNN = (Random.value > rate)? mutationRateNN: Mathf.Clamp01(mutationRateNN + Random.Range(-amount,amount)*mutationRateNN);
        mutationAmountNN = (Random.value > rate)? mutationAmountNN: Mathf.Clamp01(mutationAmountNN + Random.Range(-amount,amount)*mutationAmountNN);
        learnRate = (Random.value > rate)? learnRate: Mathf.Clamp01(learnRate + Random.Range(-amount,amount)*learnRate);
    }
}
