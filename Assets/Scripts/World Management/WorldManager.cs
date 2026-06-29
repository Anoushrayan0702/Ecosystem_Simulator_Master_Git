using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Threading.Tasks;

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

    [Header("Animal and Plant Templates")]
    public List<SpeciesTemplate> Species;
    public Dictionary<int, int> speciesLookupAnimal;
    public GameObject plantPrefab;
    public GameObject animalPrefab;
    public Transform plantsParent;
    public Transform animalsParent;

    [Header("Reinforcement Learning")]
    public Dictionary<int,List<(NeuralNetwork brain,float fitness)>> EliteBrains = new Dictionary<int,List<(NeuralNetwork,float)>>();
    private Dictionary<int,Dictionary<int, LifeExperience>> xpBuffers = new Dictionary<int,Dictionary<int, LifeExperience>>();
    private int batchSize = 100;
    private HashSet<int> speciesCurrentlyLearning = new HashSet<int>();

    [Header("Animal and Plant Numbers")]
    public int numOfSpecies;
    public List<int> numberOfAnimalsPerSpecies;
    public int numPlantClusters;


    [Header("UI References")]
    public TMPro.TextMeshProUGUI statsText; // Assign a UI Text element here
    [Header("UI settings")]
    private float uiUpdateFrequency = 0.5f;
    private float uiTimer;
    private bool moreStats = false;



    void UpdateStatsUI() {
        //Get the Sim Speed
        SimulationSpeedController speed = Instance.GetComponent<SimulationSpeedController>();
        //Info box
        string info = "<b>WORLD STATS</b>\n";
        info += $"Population: {GlobalVariables.AnimalsDict.Count}\n";
        info += $"Simulation Speed: {speed.simSpeed}x\n";
        info += $"Real time since start: " + Time.unscaledTime.ToString("f0") + "s\n";
        info += $"Simulation time since start: " + Time.time.ToString("f0") + "s\n\n";

        if ((Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKeyDown(KeyCode.M))
        {
            moreStats = (moreStats)? false: true;
        }
        if(moreStats){
            info += $"Highest Fitness By Species: \n";
            for(int i = 0; i < Species.Count; i++){
                int sID = Species[i].speciesID;
                if(EliteBrains.ContainsKey(sID)){
                    info += $"{Species[i].speciesName}: {EliteBrains[sID][0].fitness}\n";
                }else{
                    info += $"{Species[i].speciesName}: NULL\n";
                }
            }
        }        
        // Get the camera reference to check selection
        SimulationCamera cam = Camera.main.GetComponent<SimulationCamera>();
        
        if (cam.selectedAnimal != null) {
            Animal a = cam.selectedAnimal;
            info += "<b>SELECTED ANIMAL</b>\n";
            info += $"ID: {a.ID} (Species {a.speciesData.speciesName})\n";
            info += $"Energy: {a.GetCurrentEnergy():F1}\n";
            info += $"Health: {a.GetHealth():F1}\n";
            info += $"Food: {a.GetFoodStored():F1}\n";
            info += $"Water: {a.GetWaterSatisfaction():F1}\n";
            info += $"Age: {a.GetAge():F1}/{a.dna.MaxAge:F0}\n";
            info += $"Fitness: {a.GetReward():F1}\n";
        } else {
            info += "<i>Click an animal to inspect</i>";
        }

        statsText.text = info;
    }
    private void Awake(){
        // Enforce Singleton Pattern
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            GlobalVariables.InitializePrefabs(plantPrefab);
            GlobalVariables.InitialiseGrid(xCount, yCount, cellSize);
            GlobalVariables.GenerateWater(waterPercent, 4);
            numOfSpecies = Species.Count;
            speciesLookupAnimal = new Dictionary<int,int>();
            for(int i = 0; i < numOfSpecies; i++){
                int sID = Species[i].speciesID;
                speciesLookupAnimal[sID] = i;
            }
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        DisplayTerrain();
        PlacePlants(numPlantClusters, TerrainType.Land);
        SpawnInitialAnimals();
    }

    // Update is called once per frame
    int numPlants;
    Dictionary<int,int> numAnimals = new Dictionary<int,int>();
    void Update(){
        //Inputs
        if(Input.GetKey(KeyCode.RightShift) && Input.GetKeyDown(KeyCode.M)){
            moreStats = (moreStats)? false: true;
        }
        //Update variables
        numOfSpecies = Species.Count;
        numAnimals.Clear();
        numPlants = GlobalVariables.PlantsDict.Count;
        int sID;
        foreach(Animal a in GlobalVariables.AnimalsDict.Values){
            sID = a.speciesID;
            if(numAnimals.ContainsKey(sID)){
                numAnimals[sID] ++;
            }else{
                numAnimals[sID] = 1;
            }   
        }
        if(GlobalVariables.AnimalsDict.Count > 2000){
            foreach(Animal a in GlobalVariables.AnimalsDict.Values){
                a.Die();
            }
        }
    }
    void LateUpdate()
    {
        //Respawning
        if(numPlants < 200){
            PlacePlants(numPlantClusters/2, TerrainType.Land);
        }
        for(int i = 0; i < numOfSpecies; i++){
            int sID = Species[i].speciesID;
            bool speciesIsBusy = speciesCurrentlyLearning.Contains(sID);
            if(xpBuffers.ContainsKey(sID) && (xpBuffers[sID].Count >= batchSize || !numAnimals.ContainsKey(sID) || numAnimals[sID] <= (float)numberOfAnimalsPerSpecies[lookUpID(sID)]/10f) && !speciesIsBusy){
                StartCoroutine(ProcessBatchAsync(sID));     
            }
            if(!numAnimals.ContainsKey(sID) || numAnimals[sID] <= (float)numberOfAnimalsPerSpecies[lookUpID(sID)]/10f){
                SpawnInitialAnimalsBySpecies(sID);
            }
        }
        GlobalVariables.ClearAnimalsAndPlants();
        uiTimer += Time.deltaTime;
        if (uiTimer >= uiUpdateFrequency)
        {
            UpdateStatsUI();
            uiTimer = 0f;
        }
    }
    //Helper Functions
    public int lookUpID(int sID){
        return speciesLookupAnimal[sID];
    }
    //Use Methods
    private readonly object bufferLock = new object();
    public void addToBuffer(int speciesID, int ID, LifeExperience xp){
        lock(bufferLock){
            if (!xpBuffers.ContainsKey(speciesID)) {
                xpBuffers[speciesID] = new Dictionary<int, LifeExperience>();
            }
            xpBuffers[speciesID][ID] = xp;
        }        
    }
    IEnumerator ProcessBatchAsync(int sID){
        speciesCurrentlyLearning.Add(sID);

        Dictionary<int, LifeExperience> batch = new Dictionary<int,LifeExperience>(xpBuffers[sID]);
        xpBuffers[sID].Clear();

        float rate = Species[lookUpID(sID)].mutationRateNN;
        float amount = Species[lookUpID(sID)].mutationAmountNN;

        List<LifeExperience> batchWinners = batch.Values.OrderByDescending(x => x.finalFitness).Take(10).ToList();
        batch.Clear();
        List<(NeuralNetwork brain, float fitness)> elitesSnapshot = null;
        if(EliteBrains.ContainsKey(sID)){
            elitesSnapshot = EliteBrains[sID].ToList();
        }
        Task<List<(NeuralNetwork, float)>> task = Task.Run(() => {
            Parallel.ForEach(batchWinners, (xp) => {
                xp.calculateRewards();
                xp.BackpropCore();
                xp.ApplyAllGradients();
            });
            List<(NeuralNetwork brain, float fitness)> mutatedElites = null;
            if(elitesSnapshot != null){
                mutatedElites = elitesSnapshot.AsParallel().Select(elite => {
                    NeuralNetwork copy = new NeuralNetwork(elite.brain.layers);
                    copy.Mutate(rate, amount);
                    return (copy, elite.fitness * 0.95f);
                }).ToList();
            }            
            return mutatedElites;
        });
        while (!task.IsCompleted) yield return null;
        List<(NeuralNetwork brain, float fitness)> processedVeterans = task.Result;
        if(elitesSnapshot != null) elitesSnapshot.Clear();

        List<(NeuralNetwork brain,float fitness)> candidates = new List<(NeuralNetwork,float)>();     

        foreach(LifeExperience xp in batchWinners){
            NeuralNetwork improvedBrain = new NeuralNetwork(xp.currentWeights, xp.currentBiases);
            candidates.Add((improvedBrain,xp.finalFitness));
        }
        if(processedVeterans != null){
            candidates.AddRange(processedVeterans);
        }        

        EliteBrains[sID] = candidates.OrderByDescending(c => c.fitness).Take(10).ToList();
        candidates.Clear();

        speciesCurrentlyLearning.Remove(sID);
    }
    public NeuralNetwork getNewBrain(int sID, float fidelity = 0.85f){
        if(!EliteBrains.ContainsKey(sID) || EliteBrains[sID].Count == 0) return null;
        int parentA_Index = Random.Range(0,10);
        int parentB_Index = Random.Range(0,10);
        NeuralNetwork newBrain = NeuralNetwork.CrossOver(EliteBrains[sID][parentA_Index].brain,EliteBrains[sID][parentB_Index].brain,fidelity);
        return newBrain;
    }

    public void SpawnInitialAnimals(){
        Vector3 spawnPos;
        for(int i = 0; i < numOfSpecies; i++){
            int currentSpeciesID = Species[i].speciesID;
            for(int j = 0; j < numberOfAnimalsPerSpecies[i]; j++){
                spawnPos = GlobalVariables.findRandomSpawnPosAnimal(Species[i].preferredTerrain,GlobalVariables.animalBaseSize * Species[i].sizeMultiplier);
                if(spawnPos != Vector3.one * -1){
                    // No base brain found, spawn with a random brain
                    SpawnAnimal(Species[i], spawnPos, null);
                }                
            }
        }
    }
    public void SpawnInitialAnimalsBySpecies(int sID){
        Vector3 spawnPos;
        NeuralNetwork newBrain;

        int SpeciesIndex = sID - 1;
        for(int j = 0; j < numberOfAnimalsPerSpecies[SpeciesIndex]; j++){
            spawnPos = GlobalVariables.findRandomSpawnPosAnimal(Species[SpeciesIndex].preferredTerrain,GlobalVariables.animalBaseSize * Species[SpeciesIndex].sizeMultiplier);
            if(spawnPos != Vector3.one * -1){
                if (j < Mathf.FloorToInt(numberOfAnimalsPerSpecies[SpeciesIndex] * 0.8f)) {
                    newBrain = getNewBrain(sID);
                    if(j != 0 && newBrain != null){
                        //newBrain.Mutate(Species[SpeciesIndex].mutationRateNN,Species[SpeciesIndex].mutationAmountNN);
                    }                        
                    SpawnAnimal(Species[SpeciesIndex], spawnPos, null, newBrain); 
                } else {
                    // No base brain found, spawn with a random brain
                    SpawnAnimal(Species[SpeciesIndex], spawnPos, null);
                }                
            }
        }
    }
    //To spawn in Plants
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
    //To Instantiate Animals
    public Animal SpawnAnimal(SpeciesTemplate template, Vector3 position, AnimalDNA? dna, NeuralNetwork brain = null){
        int newID = GlobalVariables.GetNextAnimalID();
        GameObject obj = Instantiate(template.prefab, position, Quaternion.identity);
        obj.transform.localScale = Vector3.one * template.sizeMultiplier;
        if(animalsParent != null){
            obj.transform.SetParent(animalsParent,true);
        }
        Animal newAnimal = obj.GetComponent<Animal>();

        if(newAnimal != null){
            GlobalVariables.AnimalsDict.Add(newID, newAnimal);
            GridCell startingCell = GlobalVariables.FindCellByCoordinates(position.x, position.z);
            startingCell?.addAnimal(newID);
            newAnimal.InitialiseAnimal(template,newID, dna, brain);
        }
        return newAnimal;
    }
    //To Instantiate Plants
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
