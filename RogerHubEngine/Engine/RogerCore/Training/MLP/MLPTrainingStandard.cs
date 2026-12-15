/*
    RogerHubEngine
    *****************
    *Emotion Corp ;)
    *****************
    Copyright 2025-2026 Emotion Corp.
*/

namespace RogerHubEngine.Engine.RogerCore.Training.MLP
{
    internal class MLPTrainingStandard : MLPTrainingMethod
    {
        int inputNeuronsCount;
        int middleNeuronsCount;
        int middleLayerCount;
        int outputNeuronsCount;

        bool hasMiddleLayers;

        public override void Initialization()
        {
            base.Initialization();

            inputNeuronsCount = NN.inputNeurons!.Length;
            middleLayerCount = NN.middleNeurons!.GetLength(0);
            middleNeuronsCount = NN.middleNeurons!.GetLength(1);
            outputNeuronsCount = NN.outputNeurons!.Length;

            hasMiddleLayers = middleLayerCount > 1;
        }

        public override void PreStep()
        {
            NN.GenerateDropOut();
        }

        public override void Step(double[] input, double[] output, double[] target)
        {
            if (!Initialized) return;

            double[] errorOut = new double[outputNeuronsCount];
            double[] deltaOut = new double[outputNeuronsCount];

            double[,] errorMid = new double[middleLayerCount, middleNeuronsCount];
            double[,] deltaMid = new double[middleLayerCount, middleNeuronsCount];

            double[,] oldOutputWeights = new double[middleNeuronsCount, outputNeuronsCount];
            double[][,] oldMiddleWeights = new double[NN.middleWeights.Length][,];

            RogerCore.Initialization.CreateMiddleWeights(oldMiddleWeights, middleNeuronsCount);

            int lastMiddleWeights = middleLayerCount - 1;
            int penultimateLayer = lastMiddleWeights - 1;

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

            // output
            for (int outputNeuron = 0; outputNeuron < outputNeuronsCount; outputNeuron++)
            {
                errorOut[outputNeuron] = NN.outputNeurons[outputNeuron] - target[outputNeuron];
                deltaOut[outputNeuron] = errorOut[outputNeuron]
                    * ActivationFunc.Derivative(NN.outputNeurons[outputNeuron], NN.param.activationType);

                for (int middleNeuron = 0; middleNeuron < middleNeuronsCount; middleNeuron++)
                    NN.outputWeights[middleNeuron, outputNeuron] -= NN.middleNeurons[lastMiddleWeights, middleNeuron]
                        * deltaOut[outputNeuron]
                        * NN.param.learningRate;

                NN.OutputBias[outputNeuron] -= deltaOut[outputNeuron] * NN.param.learningRate;
            }

            // last middle layer
            for (int middleNeuron = 0; middleNeuron < middleNeuronsCount; middleNeuron++)
            {
                for (int outputNeuron = 0; outputNeuron < outputNeuronsCount; outputNeuron++)
                    errorMid[lastMiddleWeights, middleNeuron] += deltaOut[outputNeuron] * oldOutputWeights[middleNeuron, outputNeuron];

                deltaMid[lastMiddleWeights, middleNeuron] = errorMid[lastMiddleWeights, middleNeuron]
                    * ActivationFunc.Derivative(NN.middleNeurons[lastMiddleWeights, middleNeuron], NN.param.activationType)
                    * NN.DropOutMask[lastMiddleWeights, middleNeuron];

                if (hasMiddleLayers)
                    for (int middleNeuron2 = 0; middleNeuron2 < middleNeuronsCount; middleNeuron2++)
                        NN.middleWeights[penultimateLayer][middleNeuron2, middleNeuron] -= NN.middleNeurons[penultimateLayer, middleNeuron2]
                            * deltaMid[lastMiddleWeights, middleNeuron]
                            * NN.param.learningRate;
                else
                    for (int inputNeuron = 0; inputNeuron < inputNeuronsCount; inputNeuron++)
                        NN.inputWeights[inputNeuron, middleNeuron] -= input[inputNeuron]
                            * deltaMid[0, middleNeuron]
                            * NN.param.learningRate;

                NN.MiddleBias[lastMiddleWeights, middleNeuron] -= deltaMid[lastMiddleWeights, middleNeuron]
                    * NN.param.learningRate;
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
                        * ActivationFunc.Derivative(NN.middleNeurons[layer, middleNeuron], NN.param.activationType)
                        * NN.DropOutMask[layer, middleNeuron];

                    if (layer > 0)
                        for (int middleNeuron2 = 0; middleNeuron2 < middleNeuronsCount; middleNeuron2++)
                            NN.middleWeights[nextLayer][middleNeuron2, middleNeuron] -= NN.middleNeurons[nextLayer, middleNeuron2]
                                * deltaMid[layer, middleNeuron]
                                * NN.param.learningRate;

                    NN.MiddleBias[layer, middleNeuron] -= deltaMid[layer, middleNeuron]
                        * NN.param.learningRate;
                }

            // input layer
            if (hasMiddleLayers)
                for (int inputNeuron = 0; inputNeuron < inputNeuronsCount; inputNeuron++)
                    for (int middleNeuron = 0; middleNeuron < middleNeuronsCount; middleNeuron++)
                        NN.inputWeights[inputNeuron, middleNeuron] -= input[inputNeuron]
                            * deltaMid[0, middleNeuron]
                            * NN.param.learningRate;
        }

        public override void PostStep()
        {

        }
    }
}
