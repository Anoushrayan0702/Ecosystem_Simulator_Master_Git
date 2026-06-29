using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum TerrainType
{
    Land,
    Water
}
public static class GlobalVariables
{
    //Cell List and details
    public static GridCell[,] WorldGrid;
    public static int xCount;
    public static int yCount;
    public static float cellSize;

    //Cell Initialisation
    public static void InitialiseGrid(int XCount, int YCount, float CellSize){
        cellSize = CellSize;
        xCount = XCount;
        yCount = YCount;
        int cellID = 0;
        WorldGrid = new GridCell[xCount,yCount];
        for(int x = 0; x < xCount; x++){
            for(int y = 0; y < yCount; y++){
                cellID = x * yCount + y;
                WorldGrid[x,y] = new GridCell(x,y,cellID);
            }
        }
    }
    //Terrain generation
    public static void GenerateWater(float percentage, int numIterations = 3){
        int totalCount = xCount*yCount;
        int numWaterSeeds = Mathf.FloorToInt(percentage*totalCount*0.1f);
        for(int i = 0; i < numWaterSeeds; i++){
            int seedX = Random.Range(0,xCount);
            int seedY = Random.Range(0,yCount);

            int radius = Random.Range(2,6);

            ExpandWater(seedX,seedY, radius);
        }
        for(int i = 0; i < numIterations; i++){
            FloodFill();
        }
        Debug.Log($"Percentage of water is {FindWaterPercent()}%");
    }
    public static void ExpandWater(int centreX, int centreY, int maxRadius){
        for(int x = centreX - maxRadius; x <= centreX + maxRadius; x++){
            for(int y = centreY - maxRadius; y <= centreY + maxRadius; y++){
                if(x >= 0 && x < xCount && y >= 0 && y < yCount){
                    float distance = Mathf.Sqrt((x-centreX)*(x-centreX) + (y-centreY)*(y-centreY));
                    if(distance <= maxRadius){
                        float chance = (maxRadius - distance)/maxRadius;
                        if(Random.value < chance){
                            WorldGrid[x,y].setWater();
                        }
                    }
                }
            }
        }
    }
    public static void FloodFill(){
        int numSurrounding;
        bool[,] StoredChanges = new bool[xCount,yCount];
        for(int x = 0; x < xCount; x++){
            for(int y = 0; y < yCount; y++){
                numSurrounding = FindNumSurroundingWater(x,y);
                if(numSurrounding > 4){
                    StoredChanges[x,y] = true;
                }else if(numSurrounding < 4){
                    StoredChanges[x,y] = false;
                }else{
                    StoredChanges[x,y] = WorldGrid[x,y].isWater;
                }
            }    
        }
        for(int x = 0; x < xCount; x++){
            for(int y = 0; y < yCount; y++){
                if(StoredChanges[x,y]){
                    WorldGrid[x,y].setWater();
                }else{
                    WorldGrid[x,y].setLand();
                }
            }
        }
    }
    public static int FindNumSurroundingWater(int centreX, int centreY){
        int numSurrounding = 0;
        for(int x = centreX - 1; x <= centreX + 1; x++){
            for(int y = centreY - 1; y <= centreY + 1; y++){
                if(x >= 0 && x < xCount && y >= 0 && y < yCount && !(x == centreX && y == centreY)){
                    if(WorldGrid[x,y].isWater){
                        numSurrounding++;
                    }
                }
            }   
        }
        return numSurrounding;
    }
    public static float FindWaterPercent(){
        int waterCount = 0;
        for(int x = 0; x < xCount; x++){
            for(int y = 0; y < yCount; y++){
                if(WorldGrid[x,y].isWater){
                    waterCount++;
                }
            }
        }
        float percent = (float)waterCount/(xCount*yCount) * 100f;
        return percent;
    }
    //Cell Lookup
    public static GridCell FindCellByID(int cellID){
        int x = cellID/yCount;
        int y = cellID % yCount;
        // **IMPORTANT SAFETY CHECK**: Ensure coordinates are within bounds
        if (x >= 0 && x < xCount && y >= 0 && y < yCount)
        {
            return WorldGrid[x, y];
        }
        
        Debug.LogError($"CellID {cellID} is out of grid bounds ({xCount}x{yCount}).");
        return null;
    }
    public static GridCell FindCellByCoordinates(float x, float y){
        Vector2 GridCoords = ConvertToGridCoords(x,y);
        if(GridCoords.x < 0 || GridCoords.x >= xCount || GridCoords.y < 0 || GridCoords.y >= yCount){
            return null;
        }
        int xInt = Mathf.FloorToInt(GridCoords.x);
        int yInt = Mathf.FloorToInt(GridCoords.y);
        return WorldGrid[xInt,yInt];
    }
    public static Vector2 ConvertToGridCoords(float x, float y){
        int cellX = Mathf.FloorToInt(x/cellSize);
        int cellY = Mathf.FloorToInt(y/cellSize);
        return new Vector2(cellX,cellY);
    }
    public static bool isInBounds(float x, float y){
        Vector2 GridCoords = ConvertToGridCoords(x,y);
        if(GridCoords.x < 0 || GridCoords.x >= xCount || GridCoords.y < 0 || GridCoords.y >= yCount){
            return false;
        }
        return true;
    }
    public static Vector3 GetWorldPosition(float x, float y)
    {
        // Calculate the center position of the cell
        float posX = x * cellSize + (cellSize / 2f);
        float posZ = y * cellSize + (cellSize / 2f);
        
        // Assuming Y (vertical height) is 0 for flat terrain
        return new Vector3(posX, 0f, posZ); 
    }
    // This utility would typically live in WorldManager or a helper class.
    public static Vector3? GetClosestPointOnCell(GridCell cell, Vector3 position)
    {
        if(cell == null){
            return null;
        }
        // 1. Calculate the minimum world boundary (start corner) of the cell.
        // Assuming the grid starts at (0, 0, 0) and is on the XZ plane.
        float minX = cell.x * cellSize;
        float minZ = cell.y * cellSize;

        // 2. Calculate the maximum world boundary (end corner) of the cell.
        float maxX = minX + cellSize;
        float maxZ = minZ + cellSize;

        // 3. Clamp the animal's position to these boundaries.
        // The Y (vertical) position is usually the same as the animal's Y.
        float closestX = Mathf.Clamp(position.x, minX, maxX);
        float closestZ = Mathf.Clamp(position.z, minZ, maxZ);

        // 4. Return the Vector3 of the nearest point on the cell's boundary.
        return new Vector3(closestX, position.y, closestZ);
    }
    //------------------------------------------------------------------------------------------------------------------------------------------------------------------
    //Directories of Animals and Plants, and their lookups
    public static Dictionary<int, Animal> AnimalsDict = new Dictionary<int, Animal>();
    public static Dictionary<int, Plant> PlantsDict = new Dictionary<int, Plant>();
    public static int nextPlantID = -1;
    public static int nextAnimalID = -1;
    //Animal and Plant base size
    public static float animalBaseSize = 2f;
    public static float plantBaseSize = 1f;
    //Global Decay
    public static float GlobalDecayRate = 10f;
    public static Queue<int> GlobalDeathQueueAnimal = new Queue<int>();
    public static Queue<int> GlobalDeathQueuePlant = new Queue<int>();

    public static Plant FindPlantByID(int plantID){
        if(PlantsDict.TryGetValue(plantID, out Plant foundPlant)){
            return foundPlant;
        }else{
            return null;
        }
    }
    public static Animal FindAnimalByID(int animalID){
        if(AnimalsDict.TryGetValue(animalID, out Animal foundAnimal)){
            return foundAnimal;
        }else{
            return null;
        }
    }
    //Animal and Plant addition code
    public static int GetNextAnimalID(){
        nextAnimalID++;
        return nextAnimalID;
    }
    public static int GetNextPlantID(){
        nextPlantID++;
        return nextPlantID;
    }
    //Cleanup code
    public static void ClearAnimalsAndPlants(){
        while(GlobalDeathQueueAnimal.Count > 0){
            int animalID = GlobalDeathQueueAnimal.Dequeue();
            AnimalsDict.Remove(animalID);
        }
        while(GlobalDeathQueuePlant.Count > 0){
            int plantID = GlobalDeathQueuePlant.Dequeue();
            PlantsDict.Remove(plantID);
        }
    }
    //Prefab Instantiation
    public static GameObject PlantPrefab {get; private set;}

    public static void InitializePrefabs(GameObject plantPrefab){
        PlantPrefab = plantPrefab;
    }
    //Random location finding
    public static Vector3 findRandomSpawnPosAnimal(TerrainType terrain, float animalSize, float minDistanceMultiplier = 1f){
        bool terrainIsLand = (terrain == TerrainType.Land);

        bool found = false;
        Vector3 pos = Vector3.zero;
        float posX = 0;
        float posZ = 0;

        Vector3 spawnPos = Vector3.one * -1;

        int attempts = 0;
        while(!found && attempts < 1000){
            attempts++;
            int x = Random.Range(0,xCount);
            int y = Random.Range(0,yCount);

            if(WorldGrid[x,y].isLand == terrainIsLand){
                pos = GetWorldPosition(x,y);
                posX = pos.x;
                posZ = pos.z;
                found = true;
                float realX = Random.Range(posX-cellSize/2f,posX+cellSize/2f);
                float realZ = Random.Range(posZ-cellSize/2f,posZ+cellSize/2f);
                spawnPos = new Vector3(realX,0f,realZ);
                found = !(isInSmallRange(spawnPos,true,animalSize*minDistanceMultiplier));
            }
        }
        if (!found) {
            Debug.LogWarning("Could not find valid spawn position!");
            return Vector3.one * -1;
        }
        
        return spawnPos;
    }
    public static Vector3 findRandomSpawnPosPlant(TerrainType terrain, float plantSize){
        bool terrainIsLand = (terrain == TerrainType.Land);

        bool found = false;
        Vector3 pos = Vector3.zero;
        float posX = 0;
        float posZ = 0;

        Vector3 spawnPos = Vector3.one * -1;

        int attempts = 0;
        while(!found && attempts < 1000){
            attempts++;
            int x = Random.Range(0,xCount);
            int y = Random.Range(0,yCount);

            if(WorldGrid[x,y].isLand == terrainIsLand){
                pos = GetWorldPosition(x,y);
                posX = pos.x;
                posZ = pos.z;
                found = true;
                float realX = Random.Range(posX-cellSize/2f,posX+cellSize/2f);
                float realZ = Random.Range(posZ-cellSize/2f,posZ+cellSize/2f);
                spawnPos = new Vector3(realX,0f,realZ);
                found = !(isInSmallRange(spawnPos,false,plantSize*3f));                
            }
        }
        if (!found) {
            Debug.LogWarning("Could not find valid spawn position!");
            return Vector3.one * -1;
        }
        
        return spawnPos;
    }
    public static bool isInSmallRange(Vector3 position, bool type, float range){
        //***type = true: Animal, type = false: Plant***//
        bool isInRange = false;
        Vector2 GridPos = ConvertToGridCoords(position.x,position.z);
        int x = Mathf.FloorToInt(GridPos.x);
        int y = Mathf.FloorToInt(GridPos.y);
        for(int i = x - 1; i <= x + 1; i++){
            for(int j = y - 1; j <= y + 1; j++){
                if(i >= 0 && i < xCount && j >= 0 && j < yCount){
                    GridCell curCell = WorldGrid[i,j];
                    if(type){
                        foreach(int animalID in curCell.AnimalsInCell){
                            Animal curAnimal = FindAnimalByID(animalID);
                            if(curAnimal != null && Vector3.Distance(curAnimal.transform.position, position) < range){
                                isInRange = true;
                                break;
                            }
                        }
                    }else{
                        foreach(int plantID in curCell.PlantsInCell){
                            Plant curPlant = FindPlantByID(plantID);
                            if(curPlant != null && Vector3.Distance(curPlant.transform.position, position) < range){
                                isInRange = true;
                                break;
                            }
                        }
                    }
                    
                }
                if(isInRange){
                    break;
                }
            }    
            if(isInRange){
                break;
            }
        }
        return isInRange;
    }
    //------------------------------------------------------------------------------------------------------------------------------------------------------------------
    //Perception Code
    public static Vector3? FindNearestPlant(Vector3 currentPos, float perceptionRadius){
        int perceptionRadiusI = Mathf.CeilToInt(perceptionRadius);
        Vector2 currentGridCoords = ConvertToGridCoords(currentPos.x, currentPos.z);

        Plant nearest = null;
        float closestDist = float.MaxValue;

        GridCell curCell = null;
        Plant curPlant = null;

        for(int x = -perceptionRadiusI; x <= perceptionRadiusI; x++){
            for(int y = -perceptionRadiusI; y <= perceptionRadiusI; y++){
                //Checks each cell around the current one
                int checkX = Mathf.FloorToInt(currentGridCoords.x + x);
                int checkY = Mathf.FloorToInt(currentGridCoords.y + y);
                
                if(checkX >= 0 && checkX < xCount && checkY >= 0 && checkY < yCount){
                    curCell = WorldGrid[checkX,checkY];
                    foreach(int plantID in curCell.PlantsInCell){
                        curPlant = FindPlantByID(plantID);
                        if (curPlant != null && curPlant.isAlive && curPlant.foodGiven > 0){
                            float dist = Vector3.Distance(currentPos, curPlant.transform.position);
                            if(dist < closestDist && dist < perceptionRadius * cellSize){
                                closestDist = dist;
                                nearest = curPlant;
                            }
                        }
                    }
                }
            }    
        }
        Vector3? target = null;
        if(nearest != null){
            target = nearest.transform.position;
        }
        return target;
    }
    public static Animal FindNearestAnimal(Vector3 currentPos, float perceptionRadius, int speciesID, int selfID){
        int perceptionRadiusI = Mathf.CeilToInt(perceptionRadius);
        Vector2 currentGridCoords = ConvertToGridCoords(currentPos.x, currentPos.z);

        Animal nearest = null;
        float closestDist = float.MaxValue;

        GridCell curCell = null;
        Animal curAnimal = null;

        for(int x = -perceptionRadiusI; x <= perceptionRadiusI; x++){
            for(int y = -perceptionRadiusI; y <= perceptionRadiusI; y++){
                //Checks each cell around the current one
                int checkX = Mathf.FloorToInt(currentGridCoords.x + x);
                int checkY = Mathf.FloorToInt(currentGridCoords.y + y);
                
                if(checkX >= 0 && checkX < xCount && checkY >= 0 && checkY < yCount){
                    curCell = WorldGrid[checkX,checkY];
                    foreach(int animalID in curCell.AnimalsInCell){
                        if(animalID == selfID){
                            continue;
                        }
                        curAnimal = FindAnimalByID(animalID);
                        if (curAnimal != null && curAnimal.foodGiven > 0 && curAnimal.speciesID == speciesID){
                            float dist = Vector3.Distance(currentPos, curAnimal.transform.position);
                            if(dist < closestDist && dist < perceptionRadius * cellSize){
                                closestDist = dist;
                                nearest = curAnimal;
                            }
                        }
                    }
                }
            }    
        }
        return nearest;
    }
    public static Vector3? FindNearestWater(Vector3 currentPos, float perceptionRadius){
        int perceptionRadiusI = Mathf.CeilToInt(perceptionRadius);
        Vector2 currentGridCoords = ConvertToGridCoords(currentPos.x, currentPos.z);

        float sqrClosestDist = float.MaxValue;

        GridCell curCell = null;
        Vector3? closestPointOnCell = null;
        Vector3? closestPoint = null;

        for(int x = -perceptionRadiusI; x <= perceptionRadiusI; x++){
            for(int y = -perceptionRadiusI; y <= perceptionRadiusI; y++){
                int checkX = Mathf.FloorToInt(currentGridCoords.x + x);
                int checkY = Mathf.FloorToInt(currentGridCoords.y + y);

                if(checkX >= 0 && checkX < xCount && checkY >= 0 && checkY < yCount){
                    curCell = WorldGrid[checkX,checkY];
                    if(curCell != null && curCell.isWater){
                        closestPointOnCell = GetClosestPointOnCell(curCell, currentPos);
                        if(closestPointOnCell == null){
                            continue;
                        }
                        float sqrDist = (currentPos - closestPointOnCell.Value).sqrMagnitude;
                        if(sqrDist < sqrClosestDist && sqrDist < (perceptionRadius * cellSize)*(perceptionRadius * cellSize)){
                            sqrClosestDist = sqrDist;
                            closestPoint = closestPointOnCell;
                        }
                    }
                }
            }
        }
        return closestPoint;
    }
    public static GridCell FindDrinkingRangeWaterCell(Vector3 currentPos, float feedingRange){
        Vector2 currentGridCoords = ConvertToGridCoords(currentPos.x, currentPos.z);

        GridCell curCell = null;
        Vector3? closestPoint = null;

        for(int x = -1; x <= 1; x++){
            for(int y = -1; y <= 1; y++){
                int checkX = Mathf.FloorToInt(currentGridCoords.x + x);
                int checkY = Mathf.FloorToInt(currentGridCoords.y + y);

                if(checkX >= 0 && checkX < xCount && checkY >= 0 && checkY < yCount){
                    curCell = WorldGrid[checkX,checkY];
                    if(curCell != null && curCell.isWater){
                        closestPoint = GetClosestPointOnCell(curCell, currentPos);
                        if(closestPoint == null){
                            continue;
                        }
                        float dist = Vector3.Distance(currentPos, closestPoint.Value);
                        if(dist < feedingRange){
                            return curCell;
                        }
                    }
                }
            }
        }
        return null;
    }
    public static Animal FindInteractionRangeAnimal(Vector3 currentPos, float interactionRange,int speciesID, int selfID){
        Vector2 currentGridCoords = ConvertToGridCoords(currentPos.x, currentPos.z);
        GridCell curCell;
        Animal curAnimal = null;
        for(int x = -1; x <= 1; x++){
            for(int y = -1; y <= 1; y++){
                //Checks each cell around the current one
                int checkX = Mathf.FloorToInt(currentGridCoords.x + x);
                int checkY = Mathf.FloorToInt(currentGridCoords.y + y);
                
                if(checkX >= 0 && checkX < xCount && checkY >= 0 && checkY < yCount){
                    curCell = WorldGrid[checkX,checkY];
                    foreach(int animalID in curCell.AnimalsInCell){
                        if(animalID == selfID){
                            continue;
                        }
                        curAnimal = FindAnimalByID(animalID);
                        if (curAnimal != null && (curAnimal.speciesID == speciesID || speciesID == 0)){
                            float sqDist = (currentPos-curAnimal.transform.position).sqrMagnitude;
                            if(sqDist < interactionRange*interactionRange){
                                return curAnimal;
                            }
                        }
                    }
                }
            }    
        }
        return null;
    }
    public static Animal FindMatingAnimal(Vector3 currentPos, float perceptionRadius, int thisSpeciesID, int selfID){
        int perceptionRadiusI = Mathf.CeilToInt(perceptionRadius);
        Vector2 currentGridCoords = ConvertToGridCoords(currentPos.x, currentPos.z);
        
        GridCell curCell = null;
        Animal curAnimal = null;
        float dist;
        List<Animal> validMates = new List<Animal>();

        for(int x = -perceptionRadiusI; x <= perceptionRadiusI; x++){
            for(int y = -perceptionRadiusI; y <= perceptionRadiusI; y++){
                //Checks each cell around the current one
                int checkX = Mathf.FloorToInt(currentGridCoords.x + x);
                int checkY = Mathf.FloorToInt(currentGridCoords.y + y);
                
                if(checkX >= 0 && checkX < xCount && checkY >= 0 && checkY < yCount){
                    curCell = WorldGrid[checkX,checkY];
                    foreach(int animalID in curCell.AnimalsInCell){
                        if(animalID == selfID){
                            continue;
                        }
                        curAnimal = FindAnimalByID(animalID);
                        if (curAnimal != null && curAnimal.isAlive && curAnimal.speciesID == thisSpeciesID){
                            dist = Vector3.Distance(currentPos, curAnimal.transform.position);
                            if(dist < perceptionRadius * cellSize && curAnimal.GetMatingTimerValue() <= 0){
                                    validMates.Add(curAnimal);
                            }
                        }
                    }
                }
            }    
        }

        float closestDist = float.MaxValue;
        Animal target = null;
        foreach(Animal nextAnimal in validMates){
            dist = (currentPos-nextAnimal.transform.position).sqrMagnitude;
            if(dist < closestDist){
                closestDist = dist;
                target = nextAnimal;
            }
        }
        return target;
    }
    public static Plant FindInteractionRangePlant(Vector3 currentPos, float feedingRange,int speciesID){
        Vector2 currentGridCoords = ConvertToGridCoords(currentPos.x, currentPos.z);
        GridCell curCell;
        Plant curPlant = null;
        for(int x = -1; x <= 1; x++){
            for(int y = -1; y <= 1; y++){
                //Checks each cell around the current one
                int checkX = Mathf.FloorToInt(currentGridCoords.x + x);
                int checkY = Mathf.FloorToInt(currentGridCoords.y + y);
                
                if(checkX >= 0 && checkX < xCount && checkY >= 0 && checkY < yCount){
                    curCell = WorldGrid[checkX,checkY];
                    foreach(int plantID in curCell.PlantsInCell){
                        curPlant = FindPlantByID(plantID);
                        if (curPlant != null && curPlant.foodGiven > 0 && (curPlant.speciesID == speciesID || speciesID == 0)){
                            float dist = Vector3.Distance(currentPos, curPlant.transform.position);
                            if(dist < feedingRange){
                                return curPlant;
                            }
                        }
                    }
                }
            }    
        }
        return null;
    }
    //----------------------------------------------------------------------------------------------------------------------------
    //Maths
    public static float fixedStdDev = 0.1f;
    public static float SampleGaussian(float mean, float stdDev = -1f)
    {
        if(stdDev == -1f) stdDev = fixedStdDev;
        // The Box-Muller transform needs two uniform random numbers
        float u1 = 1.0f - Random.value; // (0, 1] range
        float u2 = 1.0f - Random.value;
        
        // This formula creates a standard normal distribution (mean 0, std 1)
        float randStdNormal = Mathf.Sqrt(-2.0f * Mathf.Log(u1)) * Mathf.Sin(2.0f * Mathf.PI * u2);
        
        // Scale and shift it to your specific mean and stdDev
        return mean + stdDev * randStdNormal;
    }
    public static float ActivationFxn(float weightedInput){
        return (float)System.Math.Tanh(weightedInput);
    }
    public static float ActivationDerivative(float weightedInput){
        return (1 - weightedInput*weightedInput);   
    }
    public static float[] SoftMax(float[] weightedInputs){
        //Finding max of inputs
        float maxVal = float.MinValue;
        foreach(float wIn in weightedInputs){
            maxVal = (maxVal < wIn)? wIn:maxVal;
        }
        //Finding softmaxed inputs
        float totalSum = 0f;
        float[] softMaxedInputs = new float[weightedInputs.Length];
        for(int i = 0; i < weightedInputs.Length; i++){
            weightedInputs[i] -= maxVal;
            totalSum += (float)System.Math.Exp(weightedInputs[i]);
        }
        for(int i = 0; i < weightedInputs.Length; i++){
            softMaxedInputs[i] = (float)System.Math.Exp(weightedInputs[i])/totalSum;
        }
        return softMaxedInputs;
    }
}
