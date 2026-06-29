using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SpeciesType
{
    Herbivore,
    Carnivore
}
public enum State
{
    Idle,
    SeekingFood,
    SeekingWater,
    RunningAway,
    Eating,
    Drinking,
    SeekingMate,
    Mating
}
public abstract class Animal: LivingThing
{
    [Header("Core Identity")]
    public int ID;
    public SpeciesType species;
    public TerrainType preferredTerrain;
    public bool typeL;
    public bool typeW;

    [Header("Shared Stats and Needs")]
    //Age
    public float maxAge = 600f;
    public float age;
    //Food
    public float MaxFood;
    public float FoodStored;
    public float FoodConversionEfficiency;
    //Water
    public float MaxWaterSatisfaction = 10f;
    public float WaterSatisfaction = 10f;
    //Rate of consumption
    public float FeedingRate;
    public float DrinkingRate;
    //Thresholds
    public float startDrinkingThreshold;
    public float stopDrinkingThreshold;
    public float reproductionThreshold;
    public float matingCooldown;
    public float matingTimer;
    //Water use rate
    public float WaterUseRate = 0.5f;
    //Movement speed
    public float MovementSpeed;
    //Perception
    public float perceptionRange;
    public float eatingRange = 1f;
    //State
    public State currentState = State.Idle;

    public abstract void InitialiseAnimal(int ID, TerrainType terrain);
    //State Execution Functions
    public abstract void SeekingFood();
    public abstract void SeekingWater();
    public abstract void SeekingMate();
    public abstract void Eating();
    public abstract void Drinking();
    public abstract void Reproduce();

    //Movement
    public bool Move(Vector3 target){
        Vector3 currentPos = this.transform.position;
        Vector3 predictedPos = Vector3.MoveTowards(currentPos,target,MovementSpeed * Time.deltaTime);
        GridCell predictedCell = GlobalVariables.FindCellByCoordinates(predictedPos.x,predictedPos.z);
        int maxAttempts = 36;
        int currentAttempt = 0;
        while(currentAttempt < maxAttempts){
            if(predictedCell != null && (predictedCell.isLand == typeL)){
                break;
            }
            Vector3 targetVec = predictedPos - currentPos;
            targetVec = Quaternion.Euler(0,10,0)*targetVec;
            target = currentPos + targetVec;
            predictedPos = Vector3.MoveTowards(currentPos,target,MovementSpeed * Time.deltaTime);
            predictedCell = GlobalVariables.FindCellByCoordinates(predictedPos.x,predictedPos.z);
            currentAttempt++;
        }
        if(predictedCell != null && predictedCell.isLand == typeL){
            this.transform.position = predictedPos;
            LookAt(target);
            //Position
            if(predictedCell != currentGridCell){
                if(currentGridCell != null){
                    currentGridCell.removeAnimal(this.ID);
                }
                currentGridCell = predictedCell;                    
                currentGridCell.addAnimal(this.ID);
            }
            return true;
        }   
        return false;                 
    }
    private void LookAt(Vector3 target) {
        Vector3 dir = target - transform.position;
        if (dir != Vector3.zero) {
            // Flatten the rotation so the animal doesn't tilt up/down
            dir.y = 0; 
            Quaternion targetRotation = Quaternion.LookRotation(dir);
            // Smoothly rotate over time
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }
    }
    //Energy and Turn Based Effects
    public override void GenerateEnergy(){
        float energyGen = baseMetabolism * 1.01f * Time.deltaTime;
        float foodRequired = energyGen/FoodConversionEfficiency;
        float foodUsed = Mathf.Min(FoodStored,foodRequired);

        WaterSatisfaction -= (baseMetabolism + excessMetabolism) * WaterUseRate * Time.deltaTime;
        if(WaterSatisfaction <= 0){
            WaterSatisfaction = 0;
        }
        FoodStored -= foodUsed;
        if(FoodStored <= 0){
            FoodStored = 0;
        }        
        CurrentEnergy += foodUsed * FoodConversionEfficiency;
        if(CurrentEnergy >= MaxEnergy){
            CurrentEnergy = MaxEnergy;
        }
        if(Health < MaxHealth && currentState != State.RunningAway){
            Heal();
        }
        if(age > 0){
            age -= Time.deltaTime;
        }else{
            age = 0;
        }
        if(matingTimer > 0){
            matingTimer -= Time.deltaTime;
        }else{
            matingTimer = 0;
        }
    }
    public override void DetrimentalEffects(){
        if(WaterSatisfaction == 0){
            Health -= 10f * Time.deltaTime;
        }
        if(Health <= 0 || age <= 0){
            Die();
        }
    }
    public void TakeDamage(float amount){
        Health -= amount;
        if(Health <= 0){
            Health = 0;
            Die();
        }
    }
    //Resets
    public void ResetMatingTimer(float multiple = 1f){
        matingTimer = matingCooldown * multiple;
    }
    //Update
    private bool isQueued = false;
    protected virtual void Update(){
        if(!isAlive){
            Decay();
            if (foodGiven <= 0 && !isAlive && !isQueued){
                GlobalVariables.GlobalDeathQueueAnimal.Enqueue(this.ID);
                currentGridCell.removeAnimal(this.ID);
                currentGridCell = null;
                Destroy(this.gameObject); 
                isQueued = true;
            }
        }        
    }
}
