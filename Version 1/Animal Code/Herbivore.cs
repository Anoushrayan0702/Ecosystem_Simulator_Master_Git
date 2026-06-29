using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Herbivore : Animal
{
    private float startEatingThreshold;
    private float stopEatingThreshold;

    private Animal nearestThreat = null;
    private Animal currentTarget = null;
    private Plant currentFeedingTarget = null;
    private Herbivore currentMatingTarget = null;
    private GridCell currentDrinkingTarget = null;
    private Vector3? currentTargetPos = null; 

    private float numStepsCounter = 0;
    private float persistence = 10f;
    private float fleeDistance = 4f;

    public override void InitialiseAnimal(int id, TerrainType terrain){
        ID = id;
        //Living Thing Stats
        MaxEnergy = 5f;
        CurrentEnergy = 5f;
        MaxHealth = 100f;
        Health = 100f;
        baseMetabolism = 0.125f;
        excessMetabolism = 0.0f;

        //Animal Stats
        species = SpeciesType.Herbivore;
        age = maxAge;
        MaxFood = 50f;
        FoodStored = 50f;
        FoodConversionEfficiency = 0.1f;
        FeedingRate = 10f;
        DrinkingRate = 5f;
        MovementSpeed = 2f;
        perceptionRange = 10f;
        preferredTerrain = terrain;
        typeL = (preferredTerrain == TerrainType.Land);
        typeW = (preferredTerrain == TerrainType.Water);

        //HerbivoreStats
        startEatingThreshold = 20f;
        stopEatingThreshold = 49.9f;
        startDrinkingThreshold = 3f;
        stopDrinkingThreshold = 9.9f;
        //Reproduction
        reproductionThreshold = 30f;
        matingCooldown = 8f;
        matingTimer = 0f;
        //Food Given
        foodGiven = FoodStored;

        //Position
        currentGridCell = GlobalVariables.FindCellByCoordinates(this.transform.position.x,this.transform.position.z);

    }
    void Start(){
         
    }
    protected override void Update(){
        if(isAlive){
            // 1. Check Needs (Highest Priority)
            CheckPriorities();

            // 2. Execute Current State
            ExecuteState();
            
            // 3. Metabolic Energy Generation + Cost
            DepleteEnergy();   
            GenerateEnergy();         
            DetrimentalEffects();
        }        
        base.Update();
    }
    
    //Priority Deciding
    private void CheckPriorities(){
        //Threat Detection
        nearestThreat = GlobalVariables.FindNearestAnimal(this.transform.position, perceptionRange/2f, SpeciesType.Carnivore,ID);
        if(nearestThreat != null){
            currentState = State.RunningAway;
            return;
        }
        if(currentState == State.RunningAway){
            return;
        }
        if(currentState == State.Mating){
            return;
        }
        //Currently Drinking/Eating
        if(currentState == State.Drinking){
            if(WaterSatisfaction >= stopDrinkingThreshold){
                currentState = State.Idle;
                currentDrinkingTarget = null;
            }else{
                return;
            }
        }else if(currentState == State.Eating){
            if(FoodStored >= stopEatingThreshold){
                currentState = State.Idle;
                currentFeedingTarget = null;
            }else{
                return;
            }
        }
        if(currentState == State.SeekingWater){
            if(WaterSatisfaction >= stopDrinkingThreshold){
                currentState = State.Idle;
                currentDrinkingTarget = null;
            }else{
                return;
            }
        }else if(currentState == State.SeekingFood){
            if(FoodStored >= stopEatingThreshold){
                currentState = State.Idle;
                currentFeedingTarget = null;
            }else{
                return;
            }
        }
        //Resource Needs
        if (WaterSatisfaction <= startDrinkingThreshold)
        {
            if(currentState != State.SeekingWater){
                currentTargetPos = null;
            }
            currentState = State.SeekingWater;
            return; 
        }
        if (FoodStored <= startEatingThreshold)
        {
            if(currentState != State.SeekingFood){
                currentTargetPos = null;
            }
            currentState = State.SeekingFood;
            return;
        }
        //Reproduction
        if(FoodStored >= reproductionThreshold && matingTimer <= 0){
            if(currentState != State.SeekingMate){
                currentTargetPos = null;
            }
            currentState = State.SeekingMate;
            return;
        }
        //Default
        if(currentState != State.Idle){
            currentTargetPos = null;
        }
        currentState = State.Idle;
    }
    //Choosing which function to execute
    private void ExecuteState(){
        switch(currentState){
            case State.RunningAway:
                RunningFromPredator();
                break;
            case State.Drinking:
                Drinking();
                break;
            case State.Eating:
                Eating();
                break;
            case State.SeekingWater:
                SeekingWater();
                break;
            case State.SeekingFood:
                SeekingFood();
                break;
            case State.SeekingMate:
                SeekingMate();
                break;
            case State.Mating:
                Reproduce();
                break;
            case State.Idle:
                MoveRandomly();
                break;
            default:
                MoveRandomly();
                break;
        }
        /*
        if(currentTargetPos != null && GlobalVariables.FindCellByCoordinates(currentTargetPos.Value.x,currentTargetPos.Value.z) != null && !GlobalVariables.FindCellByCoordinates(currentTargetPos.Value.x,currentTargetPos.Value.z).isLand){
            Debug.Log($"Animal {ID} is targetting Land: {GlobalVariables.FindCellByCoordinates(currentTargetPos.Value.x,currentTargetPos.Value.z).isLand}");
        }*/
    }
    //State Execution Functions
    public override void SeekingFood(){
        if(currentTargetPos == null || numStepsCounter <= 0){
            currentTargetPos = GlobalVariables.FindNearestPlant(transform.position, perceptionRange);
            if(currentTargetPos == null){
                MoveRandomly();
            }
            numStepsCounter = persistence;
        }else{
            MoveRandomly();
            return;
        }        
        currentFeedingTarget = GlobalVariables.FindEatingRangePlant(transform.position, eatingRange);
        if(currentFeedingTarget != null){
            currentState = State.Eating;
            currentTargetPos = null;
            return;
        }
        if(currentTargetPos != null){
            if(!(Move(currentTargetPos.Value))){
                currentTargetPos = null;
                numStepsCounter = 0;
            }else{
                numStepsCounter -= Time.deltaTime;
            }            
        }     
        if(numStepsCounter <= 0){
            currentState = State.Idle;
            currentTargetPos = null;
            return;
        }   
    }
    public override void SeekingWater(){
        if(currentTargetPos == null || numStepsCounter <= 0){
            currentTargetPos = GlobalVariables.FindNearestWater(transform.position,perceptionRange);
            if(currentTargetPos == null){
                MoveRandomly();
            }
            numStepsCounter = persistence;
        }
        currentDrinkingTarget = GlobalVariables.FindDrinkingRangeWaterCell(transform.position, eatingRange);
        if(currentDrinkingTarget != null){
            currentState = State.Drinking;
            currentTargetPos = null;
            return;
        }
        if(currentTargetPos != null){
            if(!(Move(currentTargetPos.Value))){
                currentTargetPos = null;
                numStepsCounter = 0;
            }else{
                numStepsCounter -= Time.deltaTime;
            }
        }
        if(numStepsCounter <= 0){
            currentState = State.Idle;
            currentTargetPos = null;
            return;
        }
    }
    private void RunningFromPredator(){
        nearestThreat = GlobalVariables.FindNearestAnimal(this.transform.position, perceptionRange/2f, SpeciesType.Carnivore,ID);
        if(nearestThreat == null){
            if(numStepsCounter <= 0){
                currentState = State.Idle;
                CheckPriorities();
                return;
            }
            numStepsCounter-= Time.deltaTime;
        }
        if(nearestThreat != null){
            numStepsCounter = persistence/5;
            currentTargetPos = this.transform.position + (this.transform.position-nearestThreat.transform.position).normalized*fleeDistance;
        }        
        if(currentTargetPos != null){
            if(!(Move(currentTargetPos.Value))){
                currentTargetPos = null;
                numStepsCounter = 0;
            }else{
                numStepsCounter -= Time.deltaTime;
            }
        }
    }
    public override void Eating(){
        currentFeedingTarget = GlobalVariables.FindEatingRangePlant(transform.position, eatingRange);
        if(currentFeedingTarget == null){
            currentState = State.SeekingFood;
            CheckPriorities();
            return;
        }
        if(currentFeedingTarget != null && currentFeedingTarget.foodGiven > 0){
            float amountToEat = FeedingRate * Time.deltaTime;
            if((MaxFood-FoodStored) < amountToEat){
                amountToEat = (MaxFood-FoodStored);                
            }
            if(currentFeedingTarget.foodGiven < amountToEat){
                amountToEat = currentFeedingTarget.foodGiven;
            }
            FoodStored += amountToEat;
            currentFeedingTarget.foodGiven -= amountToEat;
            return;
        }
    }
    public override void Drinking(){
        currentDrinkingTarget = GlobalVariables.FindDrinkingRangeWaterCell(transform.position, eatingRange);
        if(currentDrinkingTarget == null){
            currentState = State.SeekingWater;
            CheckPriorities();
            return;
        }
        if(currentDrinkingTarget != null){
            float amountToDrink = DrinkingRate * Time.deltaTime;
             if((MaxWaterSatisfaction-WaterSatisfaction) < amountToDrink){
                amountToDrink = (MaxWaterSatisfaction-WaterSatisfaction);                
            }
            WaterSatisfaction += amountToDrink;
            return;
        }
    }
    public override void SeekingMate(){
        currentTarget = GlobalVariables.FindMatingAnimal(this.transform.position, perceptionRange, species,ID);        
        if(currentTarget != null){
            currentTargetPos = currentTarget.transform.position;
            numStepsCounter = persistence; 
        }else{
            MoveRandomly();
            return;
        }
        currentMatingTarget = (Herbivore)GlobalVariables.FindInteractionRangeAnimal(transform.position, eatingRange, species,ID);
        if(currentMatingTarget != null && currentMatingTarget.matingTimer <= 0){
            currentState = State.Mating;
            currentTargetPos = null;
            return;
        }
        if(currentTargetPos != null){
            if(!(Move(currentTargetPos.Value))){
                currentTargetPos = null;
                numStepsCounter = 0;
            }else{
                if(currentTarget == null){
                    numStepsCounter -= Time.deltaTime;
                }                
            }            
        }else{
            MoveRandomly();
        }     
        if(numStepsCounter <= 0){
            currentState = State.Idle;
            currentTargetPos = null;
            return;
        }
    }
    public override void Reproduce(){
        currentMatingTarget = (Herbivore)GlobalVariables.FindInteractionRangeAnimal(transform.position, eatingRange, species,ID);
        if(currentMatingTarget == null || currentMatingTarget.matingTimer > 0){
            currentState = State.SeekingMate;
            CheckPriorities();
            return;
        }
        if(matingTimer <= 0 && this.ID > currentMatingTarget.ID){
            Vector3 spawnPos = (this.transform.position + currentMatingTarget.transform.position)/2;
            Herbivore newH = WorldManager.Instance.SpawnHerbivore(spawnPos, preferredTerrain);
            newH.ResetMatingTimer(5f);
            
            matingTimer = matingCooldown;
            currentMatingTarget.ResetMatingTimer();
            
            this.currentState = State.Idle;
            this.CheckPriorities();
            currentMatingTarget.currentState = State.Idle;
            currentMatingTarget.CheckPriorities();
            return;
        }else{
            currentState = State.Idle;
            CheckPriorities();
            return;
        }
    }
    public void MoveRandomly(){
        if(currentTargetPos == null || numStepsCounter <= 0){
            bool found = false;
            int numAttempts = 0;
            int maxAttempts = 50;
            while(!found && numAttempts < maxAttempts){
                Vector2 randCircle = Random.insideUnitCircle.normalized;
                Vector3 randDir = new Vector3(randCircle.x,0,randCircle.y);
                currentTargetPos = randDir * Random.Range(0f,perceptionRange) + this.transform.position;
                if(currentTargetPos != null && GlobalVariables.isInBounds(currentTargetPos.Value.x,currentTargetPos.Value.z) && (GlobalVariables.FindCellByCoordinates(currentTargetPos.Value.x,currentTargetPos.Value.z).isLand == typeL)){
                    found = true;
                }
                numStepsCounter = persistence;
            }
        }
        if(currentTargetPos != null && Vector3.Distance(currentTargetPos.Value,this.transform.position) < eatingRange){
            numStepsCounter = 0;
            currentTargetPos = null;
            return;
        }
        if(currentTargetPos != null){
            if(!(Move(currentTargetPos.Value))){
                currentTargetPos = null;
                numStepsCounter = 0;
            }else{
                numStepsCounter -= Time.deltaTime;
            }
        }
    }
}
