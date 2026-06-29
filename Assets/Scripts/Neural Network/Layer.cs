using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Layer
{
    //Random
    private static readonly System.Random _sysRand = new System.Random();
    //Data
    public int numNodesIn;
    public int numNodesOut;
    public float[,] weights;
    public float[] biases;
    float[] activations;

    public Layer(int numNodesIn, int numNodesOut){
        this.numNodesIn = numNodesIn;
        this.numNodesOut = numNodesOut;
        weights = new float[numNodesIn,numNodesOut];
        biases = new float[numNodesOut];

        for(int i = 0; i < numNodesOut; i++){
            biases[i] = Random.Range(-1f,1f);
            for(int j = 0; j < numNodesIn; j++){
                weights[j,i] = Random.Range(-1f,1f);
            }    
        }
    }
    public Layer(int numNodesIn, int numNodesOut, float[,] weights, float[] biases){
        this.numNodesIn = numNodesIn;
        this.numNodesOut = numNodesOut;
        this.weights = (float[,])weights.Clone();
        this.biases = (float[])biases.Clone();
    }
    public Layer Clone(){
        return new Layer(numNodesIn,numNodesOut,(float[,])weights.Clone(),(float[])biases.Clone());
    }

    public float[] CalculateOutputs(float[] inputs, bool isLastLayer = false){
        activations = new float[numNodesOut];
        float[] softMaxInputs = new float[numNodesOut - 2];

        for(int nodeOut = 0; nodeOut < numNodesOut; nodeOut++){
            float weightedInput = biases[nodeOut];
            for(int nodeIn = 0; nodeIn < numNodesIn; nodeIn++){
                weightedInput += inputs[nodeIn]*weights[nodeIn,nodeOut];
            }
            if(!isLastLayer){
                activations[nodeOut] = GlobalVariables.ActivationFxn(weightedInput);
            }else{
                if(nodeOut == 0 || nodeOut == 1){
                    activations[nodeOut] = GlobalVariables.ActivationFxn(weightedInput);
                }else{
                    softMaxInputs[nodeOut - 2] = weightedInput;
                }
            }            
        }
        if(isLastLayer){
            softMaxInputs = GlobalVariables.SoftMax(softMaxInputs);
            for(int i = 2; i < numNodesOut; i++){
                activations[i] = softMaxInputs[i-2];
            }
        }
        return activations;
    }
    public void Mutate(float mutationRate, float mutationAmount){
        for(int i = 0; i < numNodesOut; i++){
            if((float) _sysRand.NextDouble() < mutationRate){
                biases[i] += (float)(_sysRand.NextDouble() * 2 - 1)*mutationAmount;
            }
            for(int j = 0; j < numNodesIn; j++){
                if((float) _sysRand.NextDouble() < mutationRate){
                    weights[j,i] += (float)(_sysRand.NextDouble() * 2 - 1)*mutationAmount;
                    weights[j, i] = System.Math.Max(-3f, System.Math.Min(weights[j, i], 3f));
                }                
            }
        }
    }
}
