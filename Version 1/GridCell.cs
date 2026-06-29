using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridCell
{
    //Positioning
    public int x;
    public int y;
    public int cellID;
    //Terrain
    public bool isLand {get; private set;}
    public bool isWater {get; private set;}
    //Display
    public GameObject cellVisual = null;
    //Entity lists
    public HashSet<int> PlantsInCell {get; private set;}
    public HashSet<int> AnimalsInCell {get; private set;}

    public GridCell(int X, int Y, int CellID){
        x = X;
        y = Y;
        cellID = CellID;
        PlantsInCell = new HashSet<int>();
        AnimalsInCell = new HashSet<int>();
        setLand();
    }
    //Sets Terrain
    public void setWater(){
        isWater = true;
        isLand = false;
    }
    public void setLand(){
        isWater = false;
        isLand = true;
    }
    //Adds and removes Animals and Plants
    public void addAnimal(int animalID){
        Animal animal = GlobalVariables.FindAnimalByID(animalID);
        if(animal == null){
            return;
        }
        if(animal.isAlive && !(AnimalsInCell.Contains(animalID))){
            AnimalsInCell.Add(animalID);
        } 
    }
    public void addPlant(int plantID){
        Plant plant = GlobalVariables.FindPlantByID(plantID);
        if(plant == null){
            return;
        }
        if(plant.isAlive && !(PlantsInCell.Contains(plantID))){
            PlantsInCell.Add(plantID);
        } 
    }
    public void removeAnimal(int animalID){
        if(AnimalsInCell.Contains(animalID)){
            AnimalsInCell.Remove(animalID);
        }
    }
    public void removePlant(int plantID){
        if(PlantsInCell.Contains(plantID)){
            PlantsInCell.Remove(plantID);
        }
    }
}
