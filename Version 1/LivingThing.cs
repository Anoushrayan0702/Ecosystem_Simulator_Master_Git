using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class LivingThing : MonoBehaviour
{
    //Current State Properties
    public GridCell currentGridCell = null;

    [Header("Fundamental Properties")]
    public bool isAlive = true;
    public float CurrentEnergy;
    public float MaxEnergy;
    public float Health;
    public float MaxHealth;
    public float baseMetabolism;
    public float excessMetabolism;
    public float foodGiven;

    public void DepleteEnergy(){
        CurrentEnergy -= (baseMetabolism + excessMetabolism) * Time.deltaTime;
        if(CurrentEnergy <= 0){
            CurrentEnergy = 0;
            Die();
        }
    }
    public void Heal(){
        CurrentEnergy -= baseMetabolism * 5f * Time.deltaTime;
        Health = Mathf.Min(MaxHealth, Health + MaxHealth * (baseMetabolism*5f/MaxEnergy));
    }
    public void Die(){
        if(isAlive){
            isAlive = false;
            Health = 0;
        }
    }
    public void Decay(){
        if(!isAlive){
            foodGiven -= GlobalVariables.GlobalDecayRate * Time.deltaTime;
        }
        if (foodGiven < 0) foodGiven = 0;
    }
    public virtual void GenerateEnergy(){
        CurrentEnergy = MaxEnergy;
    }
    public abstract void DetrimentalEffects();

}
