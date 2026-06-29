using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldManager : MonoBehaviour
{
    //Singleton Instance
    public static WorldManager Instance {get; private set;}

    //Grid Parameters
    [Header("Grid Setup")]
    public int xCount = 200;
    public int yCount = 200;
    public float cellSize = 1f;
    public float waterPercent = 0.3f;
    public Transform terrainParent;

    [Header("Terrain Prefabs")]
    public GameObject landPrefab;
    public GameObject waterPrefab;

    [Header("Animal and Plant Prefabs")]
    public GameObject herbivorePrefab;
    public GameObject carnivorePrefab;
    public GameObject plantPrefab;
    public Transform plantsParent;
    public Transform carnivoresParent;
    public Transform herbivoresParent;

    [Header("Animal and Plant Numbers")]
    //Land Animals
    public int numHerbivoresL;
    public int numCarnivoresL;
    public int numPlantClustersL;
    //Water Animals
    public int numHerbivoresW;
    public int numCarnivoresW;
    public int numPlantClustersW;

    private void Awake(){
        // Enforce Singleton Pattern
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            GlobalVariables.InitializePrefabs(herbivorePrefab,carnivorePrefab,plantPrefab);
            GlobalVariables.InitialiseGrid(xCount, yCount, cellSize);
            GlobalVariables.GenerateWater(waterPercent, 4);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        DisplayTerrain();
        PlacePlants(numPlantClustersL, TerrainType.Land);
        PlaceCarnivores(numCarnivoresL, TerrainType.Land);
        PlaceHerbivores(numHerbivoresL, TerrainType.Land);
        PlacePlants(numPlantClustersW, TerrainType.Water);
        PlaceCarnivores(numCarnivoresW, TerrainType.Water);
        PlaceHerbivores(numHerbivoresW, TerrainType.Water);
    }

    // Update is called once per frame
    void LateUpdate()
    {
        GlobalVariables.ClearAnimalsAndPlants();
    }
    //To spawn in Animals and Plants
    public void PlaceHerbivores(int numberOfAnimals, TerrainType terrain){
        Vector3 spawnPos;
        for(int i = 0; i < numberOfAnimals; i++){
            spawnPos = GlobalVariables.findRandomSpawnPosAnimal(terrain, GlobalVariables.animalBaseSize);
            if(spawnPos != Vector3.one * -1){
                SpawnHerbivore(spawnPos,terrain);
            }            
        }
    }
    public void PlaceCarnivores(int numberOfAnimals, TerrainType terrain){
        Vector3 spawnPos;
        for(int i = 0; i < numberOfAnimals; i++){
            spawnPos = GlobalVariables.findRandomSpawnPosAnimal(terrain, GlobalVariables.animalBaseSize, 2f);
            if(spawnPos != Vector3.one * -1){
                SpawnCarnivore(spawnPos,terrain);
            }
        }
    }
    public void PlacePlants(int numberOfClusters, TerrainType terrain){
        for(int i = 0; i < numberOfClusters; i++){
            float sizeMultiplier = Random.Range(0.5f,4f);
            Vector3 seedPos = GlobalVariables.findRandomSpawnPosPlant(terrain, GlobalVariables.plantBaseSize*sizeMultiplier);
            int numLayers = Random.Range(3,12);
            ExpandPlants(seedPos,numLayers,sizeMultiplier,terrain);
        }
    }
    public void ExpandPlants(Vector3 centre, int numLayers, float sizeMultiplier, TerrainType terrain){
        bool terrainIsLand = (terrain == TerrainType.Land);

        float plantSize = GlobalVariables.plantBaseSize*sizeMultiplier;
        float maxRadius = numLayers*plantSize + 0.5f*plantSize;

        Vector3 baseOffset = new Vector3(plantSize,0,0);
        Vector3 offset = baseOffset;
        Vector3 targetPos = Vector3.zero;
     
        //To prevent redeclaration in loop
        float angle = 0f;
        float dist = 0f;
        float prob = 0f;

        CreatePlant(centre,sizeMultiplier);
        for(int i = 2; i <= numLayers; i++){
            int totalCirclesInLayer = 6*(i-1);
            angle = 360f/(float)totalCirclesInLayer;
            while(totalCirclesInLayer > 0){
                targetPos = centre + offset;
                GridCell cell = GlobalVariables.FindCellByCoordinates(targetPos.x, targetPos.z);
                if(cell != null && cell.isLand == terrainIsLand){
                    dist = Vector3.Distance(targetPos,centre);
                    if(dist < maxRadius){
                        prob = (maxRadius - dist)/maxRadius;
                        bool collides = GlobalVariables.isInSmallRange(targetPos,false,plantSize*0.8f);
                        if(!collides && Random.value < prob){
                            CreatePlant(targetPos,sizeMultiplier);
                        }
                    }                    
                }
                offset = Quaternion.Euler(0,angle,0) * offset;                
                totalCirclesInLayer--;
            }
            offset = baseOffset * (float)(i-1);
        }
    }
    //To Instantiate Animals and Plants
    public Herbivore SpawnHerbivore(Vector3 spawnPosition, TerrainType terrain){
        int newID = GlobalVariables.GetNextAnimalID();
        GameObject newAnimalObject = Instantiate(GlobalVariables.HerbivorePrefab,spawnPosition,Quaternion.identity);
        if(herbivoresParent != null){
            newAnimalObject.transform.SetParent(herbivoresParent,true);
        }
        Herbivore newHerbivore = newAnimalObject.GetComponent<Herbivore>();

        if(newHerbivore != null){
            GlobalVariables.AnimalsDict.Add(newID, newHerbivore);
            GridCell startingCell = GlobalVariables.FindCellByCoordinates(spawnPosition.x, spawnPosition.z);
            startingCell?.addAnimal(newID);
            newHerbivore.InitialiseAnimal(newID, terrain);
        }
        return newHerbivore;
    }
    public Carnivore SpawnCarnivore(Vector3 spawnPosition, TerrainType terrain){
        int newID = GlobalVariables.GetNextAnimalID();
        GameObject newAnimalObject = Instantiate(GlobalVariables.CarnivorePrefab,spawnPosition,Quaternion.identity);
        if(carnivoresParent != null){
            newAnimalObject.transform.SetParent(carnivoresParent,true);
        }
        Carnivore newCarnivore = newAnimalObject.GetComponent<Carnivore>();

        if(newCarnivore != null){
            GlobalVariables.AnimalsDict.Add(newID, newCarnivore);
            GridCell startingCell = GlobalVariables.FindCellByCoordinates(spawnPosition.x, spawnPosition.z);
            startingCell?.addAnimal(newID);
            newCarnivore.InitialiseAnimal(newID, terrain);
        }
        return newCarnivore;
    }
    public Plant CreatePlant(Vector3 spawnPos, float size){
        int newID = GlobalVariables.GetNextPlantID();
        GameObject newPlantObject = Instantiate(GlobalVariables.PlantPrefab,spawnPos,Quaternion.identity);
        newPlantObject.transform.localScale = Vector3.one * size;
        if(plantsParent != null){
            newPlantObject.transform.SetParent(plantsParent,true);
        }
        Plant newPlant = newPlantObject.GetComponent<Plant>();

        if(newPlant != null){
            GlobalVariables.PlantsDict.Add(newID, newPlant);
            GridCell startingCell = GlobalVariables.FindCellByCoordinates(spawnPos.x, spawnPos.z);
            startingCell?.addPlant(newID);
            newPlant.Initialize(newID,5f*size,5f*size,0.5f*size,20f*size);
        }
        return newPlant;
    }
    //To Display Terrain
    public void DisplayTerrain(){
        //Obtaining relevant variables
        GridCell cell;
        Vector3 worldPosition;
        GameObject prefabToUse = null;

        for(int x = 0; x < GlobalVariables.xCount; x++){
            for(int y = 0; y < GlobalVariables.yCount; y++){
                cell = GlobalVariables.WorldGrid[x,y];

                //Get World Position
                worldPosition = GlobalVariables.GetWorldPosition(x,y);
                
                //Determine Prefab
                if(cell.isLand){
                    prefabToUse = landPrefab;
                }else if(cell.isWater){
                    prefabToUse = waterPrefab;
                }
                
                //Instantiate Prefab
                GameObject cellVisual = Instantiate(prefabToUse, worldPosition, Quaternion.identity);
                cellVisual.transform.localScale = new Vector3(GlobalVariables.cellSize/10f, 1f, GlobalVariables.cellSize/10f);

                if (terrainParent != null)
                {
                    cellVisual.transform.SetParent(terrainParent,false);
                }
                cell.cellVisual = cellVisual;
            }   
        }
    }
}
