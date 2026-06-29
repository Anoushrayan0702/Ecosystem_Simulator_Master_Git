using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Plant: LivingThing
{
    //Basic Properties
    public int ID;
    public int speciesID = -1;
    public float Health;

    public void Initialize(int id, float maxEnergy = 5f, float maxHealth = 5f, float BaseMetabolism = 0.5f, float FoodGiven = 20f){
        MaxEnergy = maxEnergy;
        MaxHealth = maxHealth;
        baseMetabolism = BaseMetabolism;
        currentGridCell = GlobalVariables.FindCellByCoordinates(this.transform.position.x,this.transform.position.z);
        foodGiven = FoodGiven;
        ID = id;
        currentGridCell.addPlant(this.ID);
    }
    void Awake(){
        CurrentEnergy = MaxEnergy;
        Health = MaxHealth;
    }

    //Update
    void Update(){
        if (foodGiven <= 0){
            GlobalVariables.GlobalDeathQueuePlant.Enqueue(this.ID);
            currentGridCell.removePlant(this.ID);
            currentGridCell = null;
            Destroy(this.gameObject);
        }        
    }

    //EDIT LATER -------------------------------------------------------------------------------------------------------------------------------
    public override void DetrimentalEffects(){

    }
}
