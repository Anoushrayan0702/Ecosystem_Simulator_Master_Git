using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
public class Animal: LivingThing
{
    [Header("Data Reference")]
    public SpeciesTemplate speciesData;
    public AnimalDNA dna;    

    [Header("Visuals")]
    public Renderer meshRenderer;

    [Header("Stats and Needs")]
    //ID
    public int ID;
    //Species
    public int speciesID;
    //Energy and Health
    protected float currentEnergy;
    protected float Health;
    //Age
    protected float age = 0;
    //Food
    protected float foodStored;
    //Water
    protected float waterSatisfaction;
    //Attack
    protected float nextAttackTime = 0f;
    //Mating
    protected float matingTimer = 0f;
    //Reward
    private float curReward = 0f;
    private float totalReward = 0f;

    //Neural Network
    public NeuralNetwork brain;
    public int inputCount;

    //Life Experience
    public LifeExperience xp;
    private HashSet<int> visitedCells;

    //Feedback
    public bool lastMoveSuccess;
    public bool lastChoiceSuccess;
    public bool isTakingDamage;
    
    //Current velocity
    public float currentLinearVelocity = 0.0f;
    public float currentRotationalVelocity = 0.0f;
    //Setup
    public void InitialiseAnimal(SpeciesTemplate template, int ID, AnimalDNA? inheritedDNA, NeuralNetwork inheritedBrain = null){
        //Initial load
        this.ID = ID;
        this.speciesData = template;
        this.speciesID = template.speciesID;

        //DNA
        this.dna = inheritedDNA?? new AnimalDNA(template);
        int expectedInputCount = 6 + (dna.numOfRays * 2) + 3;
        //Brain
        if(inheritedBrain != null){
            this.brain = inheritedBrain;
            this.inputCount = this.brain.layers[0].numNodesIn;
            if (this.inputCount != expectedInputCount) {
                Debug.LogError($"Brain Mismatch! Expected {expectedInputCount} but got {inputCount}. DNA/Ray count changed! Species ID: {speciesID}");
            }
        }else{
            this.inputCount = expectedInputCount; 
            this.brain = new NeuralNetwork(GetNetworkShape());
        }
        lastMoveSuccess = true;
        lastChoiceSuccess = true;
        isTakingDamage = false;

        //Loading Stats
        currentEnergy = dna.MaxEnergy;
        Health = dna.MaxHealth;
        
        waterSatisfaction = dna.MaxWaterSatisfaction;
        foodStored = dna.MaxFood;

        //Visuals
        if (meshRenderer != null) {
            meshRenderer.material.color = dna.bodyCol;
        }else{
            // Fallback if you forgot to assign it in the Inspector
            meshRenderer = GetComponentInChildren<Renderer>();
            if(meshRenderer != null){
                meshRenderer.material.color = dna.bodyCol;
            }            
        }  

        //Load xp
        xp = new LifeExperience(this.brain.GetBrainWeights(),this.brain.GetBrainBiases(),dna.learnRate);
        visitedCells = new HashSet<int>();

        //Initial Position
        currentGridCell = GlobalVariables.FindCellByCoordinates(this.transform.position.x,this.transform.position.z);
    }
    public int[] GetNetworkShape() {
        if(inputCount > 0){
            // Total size = 1 (input) + number of hidden layers + 1 (output)
            int[] shape = new int[dna.hiddenLayers.Length + 2];
            
            shape[0] = inputCount;
            
            for (int i = 0; i < dna.hiddenLayers.Length; i++) {
                shape[i + 1] = dna.hiddenLayers[i];
            }
            
            shape[shape.Length - 1] = dna.outputCount;
            
            return shape;
        }
        return new int[] {12,8,5}; 
    }
    //-------------------------------------------------------------------------------------------------------------
    //Movement
    public bool Move(float acceleration){ 
        float totalAcceleration = acceleration - dna.LinearDrag*currentLinearVelocity;

        currentLinearVelocity += acceleration * Time.deltaTime;
        if(currentLinearVelocity <= 0.001f)
        {
            currentLinearVelocity = 0;
        }
        Vector3 displacement = this.transform.forward * currentLinearVelocity * Time.deltaTime;
        Vector3 targetPos = this.transform.position + displacement;
        GridCell predictedCell = GlobalVariables.FindCellByCoordinates(targetPos.x,targetPos.z);

        if(predictedCell != null && predictedCell.isLand == (TerrainType.Land == speciesData.preferredTerrain)){
            if(predictedCell != currentGridCell){
                if(currentGridCell != null){
                    currentGridCell.removeAnimal(this.ID);
                }
                currentGridCell = predictedCell;                    
                currentGridCell.addAnimal(this.ID);
                if(!visitedCells.Contains(currentGridCell.cellID)){
                    curReward += 8f;
                    visitedCells.Add(currentGridCell.cellID);
                }                
            }
            transform.position = targetPos;
            currentEnergy -= (Mathf.Abs(acceleration)/dna.AccelerationPower) * dna.movementEnergyCost/2f * Time.deltaTime;
            curReward -= 0.05f * (Mathf.Abs(acceleration)/dna.AccelerationPower);
            return true;
        }
        return false;
    }
    //Attacking
    private void Attack(){
        Animal target = GlobalVariables.FindInteractionRangeAnimal(transform.position,dna.FeedingRange,0,this.ID);
        if(target != null && dna.AttackPower > 0){
            if(Time.time >= nextAttackTime){
                //Attack Damage
                target.TakeDamage(dna.AttackPower);
                nextAttackTime = Time.time + dna.AttackCooldown;
                curReward += 1f;
                lastChoiceSuccess = true;
            }else{
                lastChoiceSuccess = false;
            }            
            currentEnergy -= dna.movementEnergyCost * 1.5f;
        }else{
            lastChoiceSuccess = false;
        }   
    }
    //Drinking
    public void Drink(){
        GridCell currentDrinkingTarget = GlobalVariables.FindDrinkingRangeWaterCell(transform.position, dna.FeedingRange);
        if(currentDrinkingTarget == null){
            lastChoiceSuccess = false;
            return;
        }
        float amountToDrink = dna.DrinkingRate * Time.deltaTime;
        if((dna.MaxWaterSatisfaction-waterSatisfaction) < amountToDrink){
            amountToDrink = (dna.MaxWaterSatisfaction-waterSatisfaction);                
        }
        waterSatisfaction += amountToDrink;
        curReward += 12f;
        lastChoiceSuccess = true;
        return;
    }
    //Eating
    public void Eat(){
        Animal currentFeedingTargetA;
        Plant currentFeedingTargetP;
        foreach(int sID in speciesData.preferredFoodIDs){
            if(sID < 0){
                currentFeedingTargetP = GlobalVariables.FindInteractionRangePlant(transform.position, dna.FeedingRange,sID);
                if(currentFeedingTargetP != null && currentFeedingTargetP.foodGiven > 0){
                    float amountToEat = dna.FeedingRate * Time.deltaTime;
                    if((dna.MaxFood-foodStored) < amountToEat){
                        amountToEat = (dna.MaxFood-foodStored);                
                    }
                    if(currentFeedingTargetP.foodGiven < amountToEat){
                        amountToEat = currentFeedingTargetP.foodGiven;
                    }
                    foodStored += amountToEat;
                    currentFeedingTargetP.foodGiven -= amountToEat;
                    curReward += 15f;
                    lastChoiceSuccess = true;
                    return;
                }
            }
            else if(sID > 0){
                currentFeedingTargetA = GlobalVariables.FindInteractionRangeAnimal(transform.position, dna.FeedingRange, sID, ID);
                if(currentFeedingTargetA != null && !currentFeedingTargetA.isAlive && currentFeedingTargetA.foodGiven > 0){
                    float amountToEat = dna.FeedingRate * Time.deltaTime;
                    if((dna.MaxFood-foodStored) < amountToEat){
                        amountToEat = (dna.MaxFood-foodStored);                
                    }
                    if(currentFeedingTargetA.foodGiven < amountToEat){
                        amountToEat = currentFeedingTargetA.foodGiven;
                    }
                    foodStored += amountToEat;
                    currentFeedingTargetA.foodGiven -= amountToEat;
                    curReward += 15f;
                    lastChoiceSuccess = true;
                    return;
                }
            }          
        }
        lastChoiceSuccess = false;
    }
    //Mating
    public void Reproduce(){
        Animal currentMatingTarget = GlobalVariables.FindInteractionRangeAnimal(transform.position, dna.matingRange, speciesID,ID);
        if(currentMatingTarget == null || currentMatingTarget.matingTimer > 0){
            lastChoiceSuccess = false;
            return;
        }
        if(matingTimer > 0){
            lastChoiceSuccess = false;
            return;
        }
        if(this.ID > currentMatingTarget.ID){
            //Choose location
            Vector3 spawnPos = (this.transform.position + currentMatingTarget.transform.position)/2;
            //Get new DNA and mutate it
            AnimalDNA newDNA = new AnimalDNA(dna,currentMatingTarget.dna);
            newDNA.Mutate(1,0);
            //Create the new brain
            NeuralNetwork newBrain = WorldManager.Instance.getNewBrain(speciesID);
            if(newBrain != null){
                newBrain.Mutate(newDNA.mutationRateNN, newDNA.mutationAmountNN);
            }
            //Create New Animal
            Animal newAnimal = WorldManager.Instance.SpawnAnimal(speciesData, spawnPos, newDNA, newBrain);
            newAnimal.ResetMatingTimer(5f);

            ResetMatingTimer();
            currentMatingTarget.ResetMatingTimer();
            curReward += 20f;
            lastChoiceSuccess = true;
            currentMatingTarget.lastChoiceSuccess = true;
        }
    }
    //-------------------------------------------------------------------------------------------------------------
    //Energy and Turn Based Effects
    public override void Metabolism(){
        float energyGen = dna.baseMetabolism * 1.2f * Time.deltaTime * dna.sizeMultiplier;
        float foodRequired = energyGen/dna.FoodConversionEfficiency;
        float foodUsed = Mathf.Min(foodStored,foodRequired);

        waterSatisfaction -= dna.baseMetabolism * dna.WaterUseRate * Time.deltaTime;
        if(waterSatisfaction <= 0){
            waterSatisfaction = 0;
        }
        foodStored -= foodUsed;
        if(foodStored <= 0){
            foodStored = 0;
        }        
        currentEnergy += foodUsed * dna.FoodConversionEfficiency;
        if(currentEnergy >= dna.MaxEnergy){
            currentEnergy = dna.MaxEnergy;
        }
        if(Health < dna.MaxHealth){
            Heal();
        }
        if(age < dna.MaxAge){
            age += Time.deltaTime;
        }else{
            age = dna.MaxAge;
        }
        if(matingTimer > 0){
            matingTimer -= Time.deltaTime;
        }else{
            matingTimer = 0;
        }
    }
    public override void DetrimentalEffects(){
        if(waterSatisfaction == 0){
            Health -= 10f * Time.deltaTime;
        }
        if(Health <= 0 || age >= dna.MaxAge){
            Die();
            foodGiven = foodStored;
        }
    }
    public void TakeDamage(float amount){
        Health -= amount;
        if(Health <= 0){
            Health = 0;
            Die();
            foodGiven = foodStored;
        }
        curReward -= 5f;
        isTakingDamage = true;
    }
    public void DepleteEnergy(){
        currentEnergy -= dna.baseMetabolism * Time.deltaTime * dna.sizeMultiplier;
        if(currentEnergy <= 0){
            currentEnergy = 0;
            Die();
        }
    }
    public void Heal(){
        currentEnergy -= dna.baseMetabolism * 5f * Time.deltaTime;
        Health = Mathf.Min(MaxHealth, Health + MaxHealth * (dna.baseMetabolism*5f/dna.MaxEnergy));
    }
    public void Die(){
        if(isAlive){
            isAlive = false;
            Health = 0;
            xp.setFitness(totalReward);
            WorldManager.Instance.addToBuffer(speciesID,ID,xp);
        }
    }
    //-------------------------------------------------------------------------------------------------------------
    //Resets
    public void ResetMatingTimer(float multiple = 1f){
        matingTimer = dna.matingCooldown * multiple;
    }
    //-------------------------------------------------------------------------------------------------------------
    //Neural Network Methods
    public float[] GetInputs(){
        float[] inputs = new float[inputCount];

        //Internal Stats
        inputs[0] = currentEnergy/dna.MaxEnergy;
        inputs[1] = foodStored/dna.MaxFood;
        inputs[2] = waterSatisfaction/dna.MaxWaterSatisfaction;
        inputs[3] = Mathf.Clamp01(matingTimer/dna.matingCooldown);

        //Water Finding
        Vector3 dir;
        Vector3? waterPos = GlobalVariables.FindNearestWater(this.transform.position, dna.PerceptionRange);
        if(waterPos != null){
            dir = waterPos.Value - this.transform.position;
            inputs[4] = Vector3.SignedAngle(transform.forward,dir,Vector3.up)/180f;
            inputs[5] = Mathf.Max(0, 1f - (dir.magnitude/(dna.PerceptionRange * GlobalVariables.cellSize)));
        }else{
            inputs[4] = 0;
            inputs[5] = 0;
        }

        //Raycasts
        float angleStep = dna.fieldOfView/Mathf.Max(1, dna.numOfRays - 1);
        float angle;
        
        float relationship;
        Vector3 eyePos = transform.position + (Vector3.up * 0.8f) + (transform.forward * 1.5f);

        Color rayColor = Color.white;

        for(int i = 0; i < dna.numOfRays; i++){
            angle = -dna.fieldOfView/2 + (angleStep*i);
            dir = Quaternion.Euler(0,angle,0) * transform.forward;

            inputs[6 + (i * 2)] = 0;
            inputs[7 + (i * 2)] = 0;

            if(Physics.Raycast(eyePos, dir, out RaycastHit hit, dna.PerceptionRange)){
                relationship = 0;

                Animal other = hit.collider.GetComponent<Animal>();
                if(other != null){
                    if(other.isAlive){
                        relationship = GetRelationship(other.ID);
                    }else{
                        if(other.speciesID == this.speciesID){
                            relationship = -1f;
                        }else{
                            relationship = speciesData.preferredFoodIDs.Contains(other.speciesID)? 0.9f : 0.1f;
                        }                        
                    }                    
                }else if(hit.collider.GetComponentInParent<Plant>() != null){
                    relationship = speciesData.preferredFoodIDs.Contains(-1) ? 1.0f : 0.1f;
                }
                if(relationship > 0){
                    rayColor = Color.green;
                }else if(relationship < 0){
                    rayColor = Color.red;
                }else if(relationship == 0){
                    rayColor = Color.white;
                }
                Debug.DrawLine(eyePos, hit.point, rayColor);
                inputs[6 + (i * 2)] = 1f - (hit.distance/dna.PerceptionRange);
                inputs[7 + (i * 2)] = relationship;
            }else{
                Debug.DrawLine(eyePos, eyePos + dir * dna.PerceptionRange, Color.white);
            }
        }
        inputs[inputCount - 3] = (isTakingDamage)? 0.0f : 1.0f;
        inputs[inputCount - 2] = (lastMoveSuccess)? 1.0f : 0.0f;
        inputs[inputCount - 1] = (lastChoiceSuccess)? 1.0f : 0.0f;
        isTakingDamage = false;
        return inputs;
    }
    public float GetRelationship(int otherID) {
        // 1. Is it me? 
        if (otherID == this.ID) return 0.2f; // Slight positive for "huddling" behaviors

        // 2. Look up the other animal in the global dictionary
        if (GlobalVariables.AnimalsDict.TryGetValue(otherID, out Animal otherAnimal)) {
            
            // 3. Is it my species?
            if (otherAnimal.speciesID == this.speciesID) {
                // If my mating timer is ready, it's a "Great" relationship
                return (matingTimer <= 0) ? 1.0f : 0.5f;
            }

            // 4. Is it food? (Check if its ID is in my preferred list)
            if (speciesData.preferredFoodIDs.Contains(otherAnimal.speciesID)) {
                return 0.8f; 
            }

            // 5. Is it a predator? (Check if I am in ITS preferred list)
            if (otherAnimal.speciesData.preferredFoodIDs.Contains(this.speciesID)) {
                return -1.0f; // DANGER!
            }
        }
        
        return 0f; // Neutral
    }
    public void GetOutputs(){
        float[] inputs = GetInputs();
        float[] outputs = brain.CalculateOutputs(inputs);

        //Rotate
        float sampledTurn = Mathf.Clamp(GlobalVariables.SampleGaussian(outputs[1]),-1f,1f);
        float torque = sampledTurn * dna.TurnPower;
        float totalTorque = torque - dna.RotationalDrag*currentRotationalVelocity;

        currentRotationalVelocity += totalTorque * Time.deltaTime;
        if(currentRotationalVelocity <= 0.001f)
        {
            currentRotationalVelocity = 0;
        }
        float turnAmount = currentRotationalVelocity * Time.deltaTime;
        transform.Rotate(0,turnAmount,0);
        curReward -= 0.1f * sampledTurn;
        currentEnergy -= Mathf.Abs(sampledTurn) * dna.movementEnergyCost/2f * Time.deltaTime;

        //Move
        float sampledMove = Mathf.Clamp(GlobalVariables.SampleGaussian(outputs[0]),-1f,1f);
        float accelerationAmount = sampledMove * dna.AccelerationPower;
        lastMoveSuccess = Move(accelerationAmount);

       //Attack, Eat, Drink or Mate
        float choice = Random.value;
        float cumulative = 0;
        int chosenActionIndex = -1;

        for(int i = 2; i < outputs.Length; i++){
            cumulative += outputs[i];
            if(choice < cumulative){
                chosenActionIndex = i;
                break;
            }
        }
        
        switch(chosenActionIndex){
            case 2: Drink();    break;
            case 3: Attack();   break;
            case 4: Eat();      break;
            case 5: Reproduce();break;
            case 6: break;
            default:
                lastChoiceSuccess = false;
                break;
        }

        MemoryFrame frame = new MemoryFrame(inputs,sampledMove,sampledTurn,chosenActionIndex,curReward);
        xp.addMemoryFrame(frame);
        totalReward += curReward;
        curReward = 0;
    }
    //Update
    private bool isQueued = false;
    void Update(){
        if(isAlive){
            GetOutputs();
            DepleteEnergy();    
            Metabolism();        
            DetrimentalEffects();
        }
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

    //Stats
    public float GetAge() => age;
    public float GetCurrentEnergy() => currentEnergy;
    public float GetFoodStored() => foodStored;
    public float GetWaterSatisfaction() => waterSatisfaction;
    public float GetHealth() => Health;
    public float GetReward() => totalReward; 

    public float GetMatingTimerValue() => matingTimer;
    public bool didYouDie() => !isAlive;
}
