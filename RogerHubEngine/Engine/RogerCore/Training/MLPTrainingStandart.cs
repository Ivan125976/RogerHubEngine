/*
    RogerHubEgnine
    *****************
    *Emotion Corp ;)
    *****************
    Copyright 2025-2026 Emotion Corp.
*/

using RogerHubEngine.Client;

namespace RogerHubEngine.Engine.RogerCore.Training
{
    internal class MLPTrainingStandart
    {
        readonly int inputNeuronsCount;
        readonly int middleNeuronsCount;
        readonly int middleLayerCount;
        readonly int outputNeuronsCount;

        readonly bool hasMiddleLayers;

        internal MLPTrainingStandart(NeuralNetwork NN)
        {
            if (!NN.Initialized)
                throw new InvalidOperationException(
                    "Neural Network is not initialized.");

            inputNeuronsCount = NN.inputNeurons.Length;
            middleLayerCount = NN.middleNeurons.GetLength(0);
            middleNeuronsCount = NN.middleNeurons.GetLength(1);
            outputNeuronsCount = NN.outputNeurons.Length;

            hasMiddleLayers = middleLayerCount > 1;
        }

        internal void Education(NeuralNetwork NN, Parameters param)
        {
            if (!NN.Initialized || NN.educationArray == null)
                throw new InvalidOperationException(
                    "Neural Network is not initialized.");

            double[] errorOut = new double[outputNeuronsCount];
            double[] deltaOut = new double[outputNeuronsCount];

            double[,] errorMid = new double[middleLayerCount, middleNeuronsCount];
            double[,] deltaMid = new double[middleLayerCount, middleNeuronsCount];

            double[] input = new double[inputNeuronsCount];

            double[,] oldOutputWeights = new double[middleNeuronsCount, outputNeuronsCount];
            double[][,] oldMiddleWeights = new double[NN.middleWeights.Length][,];

            Initialization.CreateMiddleWeights(oldMiddleWeights, middleNeuronsCount);

            int lastMiddleWeights = middleLayerCount - 1;
            int penultimateLayer = lastMiddleWeights - 1;

            for (int pass = 0; pass < param.passes; pass++)
            {
                for (int educationScenario = 0; educationScenario < NN.educationArray.GetLength(0); educationScenario++)
                {
                    Array.Clear(errorMid);

                    // saving the state of a neural network
                    for (int middleNeuron = 0; middleNeuron < middleNeuronsCount; middleNeuron++)
                        for (int outputNeuron = 0; outputNeuron < outputNeuronsCount; outputNeuron++)
                            oldOutputWeights[middleNeuron, outputNeuron] =
                                NN.outputWeights[middleNeuron, outputNeuron];

                    for (int layer = 0; layer < NN.middleWeights.Length; layer++)
                        for (int middleNeuron = 0; middleNeuron < middleNeuronsCount; middleNeuron++)
                            for (int middleNeuron2 = 0; middleNeuron2 < middleNeuronsCount; middleNeuron2++)
                                oldMiddleWeights[layer][middleNeuron, middleNeuron2] =
                                    NN.middleWeights[layer][middleNeuron, middleNeuron2];

                    // get neural network answer
                    for (int inputNeuron = 0; inputNeuron < inputNeuronsCount; inputNeuron++)
                        input[inputNeuron] =
                            NN.educationArray[educationScenario, inputNeuron];

                    float[,] dropOut = NN.GenerateDropOut();

                    NeuralNetwork.ForwardPropagation(NN, input, dropOut);

                    // output
                    for (int outputNeuron = 0; outputNeuron < outputNeuronsCount; outputNeuron++)
                    {
                        errorOut[outputNeuron] = NN.outputNeurons[outputNeuron] - NN.educationArray[educationScenario, inputNeuronsCount + outputNeuron];
                        deltaOut[outputNeuron] = errorOut[outputNeuron]
                            * ActivationFunc.Derivative(NN.outputNeurons[outputNeuron], param.activationType);

                        for (int middleNeuron = 0; middleNeuron < middleNeuronsCount; middleNeuron++)
                            NN.outputWeights[middleNeuron, outputNeuron] -= NN.middleNeurons[lastMiddleWeights, middleNeuron]
                                * deltaOut[outputNeuron]
                                * param.learningRate;

                        NN.Obias[outputNeuron] -= deltaOut[outputNeuron] * param.learningRate;
                    }

                    // last middle layer
                    for (int middleNeuron = 0; middleNeuron < middleNeuronsCount; middleNeuron++)
                    {
                        for (int outputNeuron = 0; outputNeuron < outputNeuronsCount; outputNeuron++)
                            errorMid[lastMiddleWeights, middleNeuron] += deltaOut[outputNeuron] * oldOutputWeights[middleNeuron, outputNeuron];

                        deltaMid[lastMiddleWeights, middleNeuron] = errorMid[lastMiddleWeights, middleNeuron]
                            * ActivationFunc.Derivative(NN.middleNeurons[lastMiddleWeights, middleNeuron], param.activationType)
                            * dropOut[lastMiddleWeights, middleNeuron];

                        if (hasMiddleLayers)
                            for (int middleNeuron2 = 0; middleNeuron2 < middleNeuronsCount; middleNeuron2++)
                                NN.middleWeights[penultimateLayer][middleNeuron2, middleNeuron] -= NN.middleNeurons[penultimateLayer, middleNeuron2]
                                    * deltaMid[lastMiddleWeights, middleNeuron]
                                    * param.learningRate;
                        else
                            for (int inputNeuron = 0; inputNeuron < inputNeuronsCount; inputNeuron++)
                                NN.inputWeights[inputNeuron, middleNeuron] -= input[inputNeuron]
                                    * deltaMid[0, middleNeuron]
                                    * param.learningRate;

                        NN.Mbias[lastMiddleWeights, middleNeuron] -= deltaMid[lastMiddleWeights, middleNeuron]
                            * param.learningRate;
                    }

                    // middle layers
                    for (int layer = lastMiddleWeights - 1; layer >= 0; layer--)
                        for (int middleNeuron = 0; middleNeuron < middleNeuronsCount; middleNeuron++)
                        {
                            int oldLayer = layer + 1;
                            int nextLayer = layer - 1;

                            for (int middleNeuron2 = 0; middleNeuron2 < middleNeuronsCount; middleNeuron2++)
                                errorMid[layer, middleNeuron] += deltaMid[oldLayer, middleNeuron2]
                                    * oldMiddleWeights[layer][middleNeuron, middleNeuron2];

                            deltaMid[layer, middleNeuron] = errorMid[layer, middleNeuron]
                                * ActivationFunc.Derivative(NN.middleNeurons[layer, middleNeuron], param.activationType)
                                * dropOut[layer, middleNeuron];

                            if (layer > 0)
                                for (int middleNeuron2 = 0; middleNeuron2 < middleNeuronsCount; middleNeuron2++)
                                    NN.middleWeights[nextLayer][middleNeuron2, middleNeuron] -= NN.middleNeurons[nextLayer, middleNeuron2]
                                        * deltaMid[layer, middleNeuron]
                                        * param.learningRate;

                            NN.Mbias[layer, middleNeuron] -= deltaMid[layer, middleNeuron]
                                * param.learningRate;
                        }

                    // input layer
                    if (hasMiddleLayers)
                        for (int inputNeuron = 0; inputNeuron < inputNeuronsCount; inputNeuron++)
                            for (int middleNeuron = 0; middleNeuron < middleNeuronsCount; middleNeuron++)
                                NN.inputWeights[inputNeuron, middleNeuron] -= input[inputNeuron]
                                    * deltaMid[0, middleNeuron]
                                    * param.learningRate;
                }
            }
        }
    }
}
