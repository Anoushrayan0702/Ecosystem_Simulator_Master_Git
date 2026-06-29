using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Carnivore : Animal
{
    private float startHuntingThreshold;
    private float stopHuntingThreshold;

    //Attack
    private float attackRate;
    private float attackCooldown;
    private float nextAttackTime;

    private Animal currentTarget = null;
    private Animal currentFeedingTarget = null;
    private Carnivore currentMatingTarget = null;
    private GridCell currentDrinkingTarget = null;    
    private Vector3? currentTargetPos = null; 

    private float numStepsCounter = 0;
    private float persistence = 10f;

    public override void InitialiseAnimal(int id, TerrainType terrain){
        ID = id;
        //Living Thing Stats
        MaxEnergy = 15f;
        CurrentEnergy = 15f;
        MaxHealth = 100f;
        Health = 100f;
        baseMetabolism = 0.15f;
        excessMetabolism = 0.0f;

        //-----Animal Stats
        species = SpeciesType.Carnivore;
        age = maxAge;
        MaxFood = 120f;
        FoodStored = 120f;
        FoodConversionEfficiency = 0.3f;
        FeedingRate = 20f;
        DrinkingRate = 5f;
        MovementSpeed = 4f;
        perceptionRange = 15f;
        preferredTerrain = terrain;
        typeL = (preferredTerrain == TerrainType.Land);
        typeW = (preferredTerrain == TerrainType.Water);

        //-----Carnivore Stats
        //Thresholds
        startHuntingThreshold = 90f;
        stopHuntingThreshold = 119.9f;
        startDrinkingThreshold = 3f;
        stopDrinkingThreshold = 9.9f;
        //Attack
        attackCooldown = 0.5f;
        attackRate = 25f;
        nextAttackTime = 0f;
        //Reproduction
        reproductionThreshold = 100f;
        matingCooldown = 30f;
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
            if(FoodStored >= stopHuntingThreshold){
                currentState = State.Idle;
                currentFeedingTarget = null;
            }else{
                return;
            }
        }
        //Currently Seeking Food/Water
        if(currentState == State.SeekingWater){
            if(WaterSatisfaction >= stopDrinkingThreshold){
                currentState = State.Idle;
                currentDrinkingTarget = null;
            }else{
                return;
            }
        }else if(currentState == State.SeekingFood){
            if(FoodStored >= stopHuntingThreshold){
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
        if (FoodStored <= startHuntingThreshold)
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
                break;
        }
        /*
        if(currentTargetPos != null && GlobalVariables.FindCellByCoordinates(currentTargetPos.Value.x,currentTargetPos.Value.z) != null && !GlobalVariables.FindCellByCoordinates(currentTargetPos.Value.x,currentTargetPos.Value.z).isLand){
            Debug.Log($"Animal {ID} is targetting Land: {GlobalVariables.FindCellByCoordinates(currentTargetPos.Value.x,currentTargetPos.Value.z).isLand}");
        }*/
    }
    //State Execution Functions
    public override void SeekingFood(){
        currentTarget = GlobalVariables.FindNearestAnimal(this.transform.position, perceptionRange, SpeciesType.Herbivore,ID);
        if(currentTarget != null){
            currentTargetPos = currentTarget.transform.position;
            numStepsCounter = persistence; 
        }else{
            MoveRandomly();
            return;
        }
        currentFeedingTarget = GlobalVariables.FindInteractionRangeAnimal(transform.position, eatingRange, SpeciesType.Herbivore,ID);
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
    public override void SeekingWater(){
        if(currentTargetPos == null || numStepsCounter == 0){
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
    public override void Eating(){
        currentFeedingTarget = GlobalVariables.FindInteractionRangeAnimal(transform.position, eatingRange, SpeciesType.Herbivore, ID);
        if(currentFeedingTarget == null){
            currentState = State.SeekingFood;
            CheckPriorities();
            return;
        }
        if(currentFeedingTarget != null){
            if(currentFeedingTarget.isAlive){
                Attack(currentFeedingTarget);
            }
            if(!currentFeedingTarget.isAlive && currentFeedingTarget.foodGiven > 0){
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
    }
    private void Attack(Animal currentFeedingTarget){
        float dist = Vector3.Distance(currentFeedingTarget.transform.position, this.transform.position);
        if(dist < eatingRange && Time.time >= nextAttackTime){
            currentFeedingTarget.TakeDamage(attackRate);
            nextAttackTime = Time.time + attackCooldown;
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
        currentMatingTarget = (Carnivore)GlobalVariables.FindInteractionRangeAnimal(transform.position, eatingRange, species,ID);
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
        currentMatingTarget = (Carnivore)GlobalVariables.FindInteractionRangeAnimal(transform.position, eatingRange, species,ID);
        if(currentMatingTarget == null || currentMatingTarget.matingTimer > 0){
            currentState = State.SeekingMate;
            CheckPriorities();
            return;
        }
        if(matingTimer <= 0 && this.ID > currentMatingTarget.ID){
            Vector3 spawnPos = (this.transform.position + currentMatingTarget.transform.position)/2;
            Carnivore newC = WorldManager.Instance.SpawnCarnivore(spawnPos, preferredTerrain);
            newC.ResetMatingTimer(5f);

            matingTimer = matingCooldown;
            currentMatingTarget.ResetMatingTimer();

            this.currentState = State.Idle;
            this.CheckPriorities();
            currentMatingTarget.currentState = State.Idle;
            currentMatingTarget.CheckPriorities();
        }else{
            currentState = State.Idle;
            CheckPriorities();
            return;
        }
    }
    public void MoveRandomly(){
        if(currentTargetPos == null || numStepsCounter == 0){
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
