using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class SaveSystem : MonoBehaviour
{
    private string SavePath => Application.persistentDataPath + "/BestBrains.json";

    void Update()
    {
        if ((Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKeyDown(KeyCode.L))
        {
            LoadEvolution();
        }
        // Detect Ctrl + S
        if ((Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKeyDown(KeyCode.S))
        {
            SaveEvolution();
        }
        // Detect Shift + G to generate the Ideal Baseline Seed
        if ((Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKeyDown(KeyCode.G))
        {
            GenerateIdealSeedFile();
        }
    }

    public void SaveEvolution()
    {
        EvolutionSaveData data = new EvolutionSaveData();
        var eliteDict = WorldManager.Instance.EliteBrains; // Your new Dictionary

        foreach (var kvp in eliteDict)
        {
            // kvp.Value is the List<(NeuralNetwork, float)>
            data.speciesSaves.Add(new SpeciesSaveEntry(kvp.Key, kvp.Value));
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
        Debug.Log($"<color=green>Elite Library Saved!</color> Path: {SavePath}");
    }

    public void LoadEvolution()
    {
        if (!File.Exists(SavePath)) return;

        string json = File.ReadAllText(SavePath);
        EvolutionSaveData data = JsonUtility.FromJson<EvolutionSaveData>(json);

        // 1. Clear current elite memory
        WorldManager.Instance.EliteBrains.Clear();

        foreach (var entry in data.speciesSaves)
        {
            List<(NeuralNetwork, float)> restoredElites = new List<(NeuralNetwork, float)>();
            
            foreach (var eliteData in entry.eliteBrains)
            {
                restoredElites.Add((eliteData.ToNeuralNetwork(), eliteData.fitness));
            }

            WorldManager.Instance.EliteBrains[entry.speciesID] = restoredElites;
        }

        // 2. Kill all current animals to force a "Rebirth" from the loaded DNA
        foreach (Animal a in GlobalVariables.AnimalsDict.Values)
        {
            a.Die(); 
        }

        Debug.Log("<color=cyan>Elite DNA Loaded. Reincarnating Species...</color>");
    }
    public void GenerateIdealSeedFile()
    {
        EvolutionSaveData data = new EvolutionSaveData();

        List<SpeciesTemplate> speciesInSim = WorldManager.Instance.Species;
        // Assumption: Species ID 1 = Deer, Species ID 2 = Wolves
        // (Adjust these IDs to match your Species IDs if necessary)
        foreach(SpeciesTemplate species in speciesInSim)
        {
            data.speciesSaves.Add(GenerateSpeciesSave(species));    
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
        
        Debug.Log($"<color=orange>Ideal Baseline Seed Generated successfully!</color> Saved to: {SavePath}. Press Shift + L to load it into execution context!");
    }
    private SpeciesSaveEntry GenerateSpeciesSave(SpeciesTemplate species){
        List<(NeuralNetwork brain, float fitness)> Elites = new List<(NeuralNetwork brain, float fitness)>();
        int inNodes = 9 + species.numOfRays * 2;
        List<int> hNodeList = species.hiddenLayers.ToList();
        int outNodes = 6;
        for (int c = 0; c < 10; c++)
        {
            Layer[] layers = new Layer[hNodeList.Count+1];
            //Total Weight/Bias Matrices
            float[][,] weights = new float[layers.Length][,];
            float[][] biases = new float[layers.Length][];
            // LAYER 0 -> INPUT TO HL1
            //Weight/Bias First Set
            weights[0] = new float[inNodes,hNodeList[0]];
            biases[0] = new float[hNodeList[0]];
            // Establish dedicated functional tracks in our hidden layer safely
            // We use modulo (%) wrapping just in case a species has fewer than 6 hidden nodes
            int tThirst = 0 % hNodeList[0];
            int tHunger = 1 % hNodeList[0];
            int tMating = 2 % hNodeList[0];
            int tLeft   = 3 % hNodeList[0];
            int tRight  = 4 % hNodeList[0];
            int tStuck  = 5 % hNodeList[0];

            while(tThirst < hNodeList[0])
            {
                weights[0][2, tThirst] = -4.0f; // Low water satisfaction triggers Thirst Track    
                tThirst += 6;
            }
            while(tHunger < hNodeList[0])
            {
                weights[0][1, tHunger] = -4.0f; // Low food stored triggers Hunger Track
                tHunger += 6;
            }
            while(tMating < hNodeList[0])
            {
                weights[0][3, tMating] = -4.0f; // Low Mating Timer triggers Mating Track
                tMating += 6;
            }

            // Static Water Vector steering
            while(tLeft < hNodeList[0])
            {
                weights[0][4, tLeft]  = -2.5f; // Water on left triggers Left Turn Track
                tLeft += 6;
            }
            tLeft   = 3 % hNodeList[0];
            while(tRight < hNodeList[0])
            {
                weights[0][4, tRight] =  2.5f; // Water on right triggers Right Turn Track
                tRight += 6;
            }
            tRight  = 4 % hNodeList[0];

            for (int r = 0; r < species.numOfRays; r++)
            {
                int relationshipInputIndex = 6 + (r * 2);
                float relativePosition = (float)r / (species.numOfRays - 1); // 0.0 (Far Left) to 1.0 (Far Right)

                if (relativePosition < 0.45f) // Ray points Left
                {
                    while(tLeft < hNodeList[0])
                    {
                        weights[0][relationshipInputIndex, tLeft]  =  2.0f; // Positive target? Steer toward it
                        tLeft += 6;
                    }
                    while(tLeft < hNodeList[0])
                    {
                        weights[0][relationshipInputIndex, tRight] = -2.0f; // Negative target? Flee right
                        tRight += 6;
                    }
                }
                else if (relativePosition > 0.55f) // Ray points Right
                {
                    while(tRight < hNodeList[0])
                    {
                        weights[0][relationshipInputIndex, tRight] =  2.0f; // Positive target? Steer toward it
                        tRight += 6;
                    }
                    while(tLeft < hNodeList[0])
                    {
                        weights[0][relationshipInputIndex, tLeft]  = -2.0f; // Negative target? Flee left
                        tLeft += 6;
                    }
                }
                else // Center Ray
                {
                    while(tRight < hNodeList[0])
                    {
                        weights[0][relationshipInputIndex, tRight] = -3.0f; // Danger ahead? Swerve right out of the way
                        tRight += 6;
                    }
                }
            }
            while(tStuck < hNodeList[0])
            {
                weights[0][inNodes - 3, tStuck] = -5.0f;
                weights[0][inNodes - 2, tStuck] = -5.0f;
                tStuck += 6;
            }

            layers[0] = new Layer(inNodes, hNodeList[0],weights[0],biases[0]);

            //HIDDEN LAYERS
            for(int i = 1; i < layers.Length - 1; i++)
            {
                int nodesIn = hNodeList[i-1];
                int nodesOut = hNodeList[i];
                weights[i] = new float[nodesIn, nodesOut];
                biases[i] = new float[nodesOut];
                for (int j = 0; j < nodesIn; j++)
                {
                    for (int k = 0; k < nodesOut; k++)
                    {
                        // If they match perfectly, or wrap smoothly in both directions, open the gate
                        if (j == k || (j % nodesOut == k) || (k % nodesIn == j))
                        {
                            weights[i][j, k] = 1.0f;
                        }
                    } 
                }
                layers[i] = new Layer(hNodeList[i-1], hNodeList[i],weights[i],biases[i]);
            }
            //FINAL LAYER: FINAL HL TO OUTPUT
            weights[layers.Length - 1] = new float[hNodeList[^1],outNodes];
            biases[layers.Length - 1] = new float[outNodes];
            tThirst = 0 % hNodeList[^1];
            tHunger = 1 % hNodeList[^1];
            tMating = 2 % hNodeList[^1];
            tLeft   = 3 % hNodeList[^1];
            tRight  = 4 % hNodeList[^1];
            tStuck  = 5 % hNodeList[^1];

            // Out: [0]=Move, [1]=Turn, [2]=Drink, [3]=Attack, [4]=Eat, [5]=Reproduce
            // Thirst -> Run & Drink
            while(tThirst < hNodeList[^1]) 
            {
                weights[layers.Length - 1][tThirst, 0] = 1.5f;  
                weights[layers.Length - 1][tThirst, 2] = 5.0f;
                tThirst += 6;
            }
            // Hunger -> Run & Attack & Eat
            while(tHunger < hNodeList[^1]) 
            {
                weights[layers.Length - 1][tHunger, 0] = 2.0f;
                weights[layers.Length - 1][tHunger, 3] = 2.0f;  
                weights[layers.Length - 1][tHunger, 4] = 5.0f;
                tHunger += 6;
            }
            // Mating -> Run & Breed 
            while(tMating < hNodeList[^1]) 
            {
                weights[layers.Length - 1][tMating, 0] = 1.0f;  
                weights[layers.Length - 1][tMating, 5] = 5.0f;
                tMating += 6;
            }
            while(tLeft < hNodeList[^1]) 
            {
                weights[layers.Length - 1][tLeft, 1]  = -4.0f; // Left Track translates to negative turn value (Left)
                tLeft += 6;
            }
            while(tRight < hNodeList[^1]) 
            {
                weights[layers.Length - 1][tRight, 1] =  4.0f; // Right Track translates to positive turn value (Right)
                tRight += 6;
            }

            // Stuck -> Halt and Spin hard right
            while(tStuck < hNodeList[^1]) 
            {
                weights[layers.Length - 1][tStuck, 0] = -2.0f; 
                weights[layers.Length - 1][tStuck, 1] = 5.0f;  
                tStuck += 6;
            }

            // Give every creature a default forward cruise bias in its last layer
            biases[layers.Length - 1][0] = 1.0f;

            layers[^1] = new Layer(hNodeList[^1], outNodes,weights[layers.Length-1],biases[layers.Length-1]);

            Elites.Add((new NeuralNetwork(layers),5000.0f));
        }
        return new SpeciesSaveEntry(species.speciesID, Elites);
    }
}

// --- DATA STRUCTURES FOR SERIALIZATION ---

[System.Serializable]
public class EvolutionSaveData
{
    public List<SpeciesSaveEntry> speciesSaves = new List<SpeciesSaveEntry>();
}

[System.Serializable]
public class SpeciesSaveEntry
{
    public int speciesID;
    // Store all 10 elites, keeping their fitness scores
    public List<EliteBrainSaveData> eliteBrains = new List<EliteBrainSaveData>();

    public SpeciesSaveEntry(int id, List<(NeuralNetwork brain, float fitness)> elites)
    {
        speciesID = id;
        foreach (var elite in elites)
        {
            eliteBrains.Add(new EliteBrainSaveData(elite.brain, elite.fitness));
        }
    }
}

[System.Serializable]
public class EliteBrainSaveData
{
    public float fitness;
    public List<LayerSaveData> layers = new List<LayerSaveData>();

    public EliteBrainSaveData(NeuralNetwork nn, float f)
    {
        fitness = f;
        foreach (var layer in nn.layers)
        {
            layers.Add(new LayerSaveData(layer));
        }
    }

    public NeuralNetwork ToNeuralNetwork()
    {
        Layer[] reconstructedLayers = new Layer[layers.Count];
        for (int i = 0; i < layers.Count; i++)
            reconstructedLayers[i] = layers[i].ToLayer();
        return new NeuralNetwork(reconstructedLayers);
    }
}

[System.Serializable]
public class LayerSaveData
{
    public int inNodes;
    public int outNodes;
    public float[] weightsFlattened;
    public float[] biases;

    public LayerSaveData(Layer layer)
    {
        inNodes = layer.numNodesIn;
        outNodes = layer.numNodesOut;
        biases = (float[])layer.biases.Clone();

        // Flatten 2D [,] to 1D []
        weightsFlattened = new float[inNodes * outNodes];
        for (int i = 0; i < inNodes; i++)
            for (int j = 0; j < outNodes; j++)
                weightsFlattened[i * outNodes + j] = layer.weights[i, j];
    }

    public Layer ToLayer()
    {
        float[,] weights2D = new float[inNodes, outNodes];
        for (int i = 0; i < inNodes; i++)
            for (int j = 0; j < outNodes; j++)
                weights2D[i, j] = weightsFlattened[i * outNodes + j];

        return new Layer(inNodes, outNodes, weights2D, biases);
    }
}