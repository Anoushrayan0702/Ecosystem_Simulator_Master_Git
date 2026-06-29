using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NeuralNetwork
{
    public Layer[] layers;

    public NeuralNetwork(params int[] layerSizes){
        layers = new Layer[layerSizes.Length - 1];
        for(int i = 0; i < layers.Length; i++){
            layers[i] = new Layer(layerSizes[i], layerSizes[i+1]);
        }
    }
    public NeuralNetwork(Layer[] Layers){
        layers = new Layer[Layers.Length];
        for(int i = 0; i < Layers.Length; i++){
            layers[i] = Layers[i].Clone();
        }
    }
    public NeuralNetwork(float[][,] totalWeights, float[][] totalBiases){
        layers = new Layer[totalWeights.Length];
        for(int i = 0; i < layers.Length; i++){
            layers[i] = new Layer(totalWeights[i].GetLength(0),totalWeights[i].GetLength(1),totalWeights[i],totalBiases[i]);
        }
    }
    public void Mutate(float rate, float amount){
        foreach(Layer layer in layers){
            layer.Mutate(rate,amount);
        }
    }
    public static NeuralNetwork CrossOver(NeuralNetwork parentA, NeuralNetwork parentB, float fidelity = 0.5f) {
        // 1. Create a blank brain with the same structure
        // We clone the structure from Parent A
        NeuralNetwork child = new NeuralNetwork(parentA.layers); 

        for (int l = 0; l < child.layers.Length; l++) {
            int rows = child.layers[l].numNodesIn;
            int cols = child.layers[l].numNodesOut;

            // 2. Crossover Weights
            for (int i = 0; i < rows; i++) {
                for (int j = 0; j < cols; j++) {
                    // Usually 50% chance to inherit from A, 50% from B
                    if (Random.value > fidelity) {
                        child.layers[l].weights[i, j] = parentA.layers[l].weights[i, j];
                    } else {
                        child.layers[l].weights[i, j] = parentB.layers[l].weights[i, j];
                    }
                }
            }

            // 3. Crossover Biases
            for (int j = 0; j < cols; j++) {
                if (Random.value > 0.5f) {
                    child.layers[l].biases[j] = parentA.layers[l].biases[j];
                } else {
                    child.layers[l].biases[j] = parentB.layers[l].biases[j];
                }
            }
        }
        return child;
    }
    public float[] CalculateOutputs(float[] inputs){
        for(int i = 0; i < layers.Length; i++){
            if(i != layers.Length - 1){
                inputs = layers[i].CalculateOutputs(inputs,false);
            }else{
                inputs = layers[i].CalculateOutputs(inputs,true);
            }
            
        }
        return inputs;
    }
    public float[][] FindAllActivations(float[] inputs){
        float[][] allActivations = new float[layers.Length + 1][];
        allActivations[0] = inputs;

        for(int i = 0; i < layers.Length; i++){
            allActivations[i+1] = layers[i].CalculateOutputs(allActivations[i], (i == layers.Length - 1));
        }
        return allActivations;
    }
    public void ApplyGradients(float[][,] wGrads, float[][] bGrads){
        for(int i = 0; i < layers.Length; i++){
            for(int numOutput = 0; numOutput < layers[i].numNodesOut; numOutput++){
                layers[i].biases[numOutput] += bGrads[i][numOutput];
                for(int numInput = 0; numInput < layers[i].numNodesIn; numInput++){
                    layers[i].weights[numInput,numOutput] += wGrads[i][numInput,numOutput];
                }   
            }
        }
    }
    public float[][,] GetBrainWeights(){
        float[][,] totalWeights = new float[layers.Length][,];
        for(int i = 0; i < layers.Length; i++){
            totalWeights[i] = new float[layers[i].numNodesIn,layers[i].numNodesOut];
            System.Array.Copy(layers[i].weights, totalWeights[i], layers[i].weights.Length);
        }
        return totalWeights;
    }
    public float[][] GetBrainBiases(){
        float[][] totalBiases = new float[layers.Length][];
        for(int i = 0; i < layers.Length; i++){
            totalBiases[i] = new float[layers[i].numNodesOut];
            System.Array.Copy(layers[i].biases, totalBiases[i], layers[i].biases.Length);
        }
        return totalBiases;
    }
}
