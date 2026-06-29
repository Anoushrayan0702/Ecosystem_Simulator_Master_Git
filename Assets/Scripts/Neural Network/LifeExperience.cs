using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LifeExperience
{
    //Learn Rate
    public float learnRate;
    //Fitness
    public float finalFitness = 0f;
    //LE-specific fields
    public List<MemoryFrame> memories = new List<MemoryFrame>();

    public float[][,] currentWeights;
    public float[][] currentBiases;
    int numLayers;
    NeuralNetwork currentNetwork;

    public float[][,] weightGradients;
    public float[][] biasGradients;

    public LifeExperience(float[][,] curWeights, float[][] curBiases, float _learnRate){
        learnRate = _learnRate;
        numLayers = curWeights.Length;
        
        currentWeights = new float[numLayers][,];
        currentBiases = new float[numLayers][];

        weightGradients = new float[numLayers][,];
        biasGradients = new float[numLayers][];

        for(int l = 0; l < numLayers; l++){
            int inputs = curWeights[l].GetLength(0);
            int outputs = curWeights[l].GetLength(1);

            currentWeights[l] = new float[inputs,outputs];
            System.Array.Copy(curWeights[l], currentWeights[l], curWeights[l].Length);
            currentBiases[l] = new float[outputs];
            System.Array.Copy(curBiases[l],currentBiases[l],curBiases[l].Length);


            weightGradients[l] = new float[inputs, outputs];
            biasGradients[l] = new float[outputs];
        }
    }
    public void addMemoryFrame(MemoryFrame frame){
        memories.Add(frame);
    }
    public void calculateRewards(float gamma = 0.98f){
        float runningG = 0;
        for(int i = memories.Count -1; i >= 0; i--){
            MemoryFrame memory = memories[i];
            runningG = memory.Reward + gamma * runningG;
            memory.Gt = runningG;
            memories[i] = memory;
        }
        float sum = 0;
        for (int i = 0; i < memories.Count; i++) {
            sum += memories[i].Gt;
        }
        float mean = sum / memories.Count;

        // 3. CALCULATE STANDARD DEVIATION
        float sumSqDiff = 0;
        for (int i = 0; i < memories.Count; i++) {
            float diff = memories[i].Gt - mean;
            sumSqDiff += diff * diff;
        }
        // We add a tiny 'epsilon' (1e-8) to avoid dividing by zero if stdDev is 0
        float stdDev = Mathf.Sqrt(sumSqDiff / memories.Count) + 1e-8f;

        // 4. APPLY STANDARDIZATION
        for (int i = 0; i < memories.Count; i++) {
            MemoryFrame frame = memories[i];
            frame.Gt = (frame.Gt - mean) / stdDev;
            memories[i] = frame;
        }
    }
    public void setFitness(float fitness){
        finalFitness = fitness;
    }
    public void BackpropCore(){
        float[][] neuronTrace;
        float[] errorSums;
        float[] previousErrorSums = null;
        int numInputs;
        int numOutputs;
        float errorOut;
        float target;
        float denom;
        currentNetwork = new NeuralNetwork(currentWeights,currentBiases);
        for(int i = 0; i < memories.Count; i++){
            MemoryFrame frame = memories[i];
            errorSums = null;       
            previousErrorSums = null;       
            neuronTrace = currentNetwork.FindAllActivations(frame.inputs);
            for(int j = numLayers - 1; j >= 0; j--){
                numInputs = currentWeights[j].GetLength(0);
                numOutputs = currentWeights[j].GetLength(1);
                errorSums = new float[numInputs];
                for(int output = 0; output < numOutputs; output++){
                    if(j == numLayers - 1){
                        if(output == 0){
                            target = frame.move;
                            denom = (GlobalVariables.fixedStdDev*GlobalVariables.fixedStdDev);
                        }else if(output == 1){
                            target = frame.turn;
                            denom = (GlobalVariables.fixedStdDev*GlobalVariables.fixedStdDev);
                        }else{
                            target = (output == frame.actionTakenIndex)? 1:0;
                            denom = 1f;
                        }
                        errorOut = (target - neuronTrace[j+1][output])/denom;
                    }else{
                        errorOut = previousErrorSums[output]*GlobalVariables.ActivationDerivative(neuronTrace[j+1][output]);
                    }
                    biasGradients[j][output] += errorOut*frame.Gt;
                    for(int input = 0; input < numInputs; input++){
                        errorSums[input] += errorOut*currentWeights[j][input,output];
                        weightGradients[j][input,output] += errorOut*neuronTrace[j][input]*frame.Gt;
                    }                                        
                }
                previousErrorSums = errorSums;
            }
        }   
    }
    public void ApplyAllGradients() {
        float avgMultiplier = learnRate / memories.Count; 

        for(int i = 0; i < numLayers; i++) {
            for(int nOut = 0; nOut < currentWeights[i].GetLength(1); nOut++) {
                // Apply averaged bias gradient
                currentBiases[i][nOut] += biasGradients[i][nOut] * avgMultiplier;
                
                for(int nIn = 0; nIn < currentWeights[i].GetLength(0); nIn++) {
                    // Apply averaged weight gradient
                    currentWeights[i][nIn, nOut] += weightGradients[i][nIn, nOut] * avgMultiplier;
                }
            }
        }
    }
}
public struct MemoryFrame
{
    public float[] inputs;
    public float move;
    public float turn;
    public int actionTakenIndex;
    public float Reward;
    public float Gt;

    public MemoryFrame(float[] _inputs, float _move, float _turn, int _actionTakenIndex, float _reward){
        inputs = new float[_inputs.Length];
        System.Array.Copy(_inputs, inputs, _inputs.Length);
        move = _move;
        turn = _turn;
        actionTakenIndex = _actionTakenIndex;
        Reward = _reward;
        Gt = 0;
    }
}
