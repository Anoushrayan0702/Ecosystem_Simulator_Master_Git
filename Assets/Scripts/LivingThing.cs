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
    public float MaxHealth;
    public float baseMetabolism;
    public float foodGiven;

    public void Decay(){
        if(!isAlive){
            foodGiven -= GlobalVariables.GlobalDecayRate * Time.deltaTime;
        }
        if (foodGiven < 0) foodGiven = 0;
    }
    public virtual void Metabolism(){
        CurrentEnergy = MaxEnergy;
    }
    public abstract void DetrimentalEffects();

}
