/* 
    RogerHubEngine
    *****************
    *Emotion Corp ;)*
    *****************
    Copyright 2025-2026 Emotion Corp.
*/

using MemoryPack;
using RogerHubEngine.Client;
using RogerHubEngine.Engine.UI;
using System.Diagnostics.CodeAnalysis;
using static RogerHubEngine.Engine.UI.CUI;
using static RogerHubEngine.RogerCore.Utils.RogerMath;

namespace RogerHubEngine.Engine.RogerCore
{
    /// <summary>
    /// Main Neural Network class
    /// </summary>
    [MemoryPackable]
    public sealed partial class NeuralNetwork(Parameters param) : IDisposable, ICloneable
    {
        /// <summary>
        /// Neural Network Parameters
        /// </summary>
        public Parameters param = param;

        /// <summary>
        /// Flag indicating whether Roger has been created
        /// </summary>
        public bool rogerIsCreated = false;

        /// <summary>
        /// An array containing training data
        /// </summary>
        public double[,]? educationArray;

        /// <summary>
        /// Array of input neurons
        /// </summary>
        public double[]? inputNeurons;

        /// <summary>
        /// Array of middle neurons
        /// </summary>
        public double[,]? middleNeurons;

        /// <summary>
        /// Array of output neurons
        /// </summary>
        public double[]? outputNeurons;

        /// <summary>
        /// Array of input weights (I->M)
        /// </summary>
        public double[,]? inputWeights;

        /// <summary>
        /// Array of middle weights (M->M)
        /// </summary>
        public double[][,]? middleWeights;

        /// <summary>
        /// Array of output weights (M->O)
        /// </summary>
        public double[,]? outputWeights;

        /// <summary>
        /// Array of middle biases
        /// </summary>
        public double[,]? MiddleBias;

        /// <summary>
        /// Array of output biases
        /// </summary>
        public double[]? OutputBias;

        private float[,] dropOutMask = new float[param.layers - 2, param.middleNeuronsCount];
        public float[,] DropOutMask
        {
            get
            {
                return dropOutMask;
            }
        }

        /// <summary>
        /// Generate new DropOut mask
        /// </summary>
        public void GenerateDropOut()
        {
            dropOutMask = RefreshDropOut();
        }

        /// <summary>
        /// Generates a DropOut table
        /// </summary>
        /// <returns></returns>
        private float[,] RefreshDropOut()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            float[,] masks = new float[dropOutMask.GetLength(0), dropOutMask.GetLength(1)];

            float keepProb = 1.00f - param.DropOutPercent * 0.01f;

            if (param.DropOutPercent == 0)
            {
                for (int i = 0; i < masks.GetLength(0); i++)
                    for (int j = 0; j < masks.GetLength(1); j++)
                        masks[i, j] = 1.0f;
                return masks;
            }
            else
            {
                for (int i = 0; i < masks.GetLength(0); i++)
                {
                    for (int j = 0; j < masks.GetLength(1); j++)
                    {
                        if (rand.NextDouble() < param.DropOutPercent / 100.0)
                            masks[i, j] = 0;
                        else
                            masks[i, j] = 1.0f / keepProb;
                    }
                }
            }
            return masks;
        }

        /// <summary>
        /// Sum weights (I->M)
        /// </summary>
        /// <param name="oldWeights">Input weights</param>
        /// <param name="oldNeurons">Input neurons</param>
        /// <param name="newNeurons">Middle neurons</param>
        /// <param name="biases">Middle biases</param>
        public static void SumWeights(double[,] oldWeights, double[] oldNeurons, double[,] newNeurons, double[,] biases)
        {
            for (int i = 0; i < newNeurons.GetLength(1); i++)
            {
                double temp = 0;
                for (int j = 0; j < oldNeurons.Length; j++)
                    temp += oldWeights[j, i] * oldNeurons[j];
                temp += biases[0, i];
                newNeurons[0, i] = Tanh(temp);
            }
        }

        /// <summary>
        /// Sum weights (M->M)
        /// </summary>
        /// <param name="oldWeights">Middle weights</param>
        /// <param name="neurons">Middle neurons</param>
        /// <param name="biases">Middle biases</param>
        /// <param name="layer">Layer</param>
        public static void SumWeights(double[,] oldWeights, double[,] neurons, double[,] biases, int layer) //нахождение новых нейронов (middle -> middle)
        {
            for (int i = 0; i < neurons.GetLength(1); i++)
            {
                double temp = 0;
                for (int j = 0; j < neurons.GetLength(1); j++)
                    temp += oldWeights[j, i] * neurons[layer, j];
                temp += biases[layer + 1, i];
                neurons[layer + 1, i] = Tanh(temp);
            }
        }

        /// <summary>
        /// Sum weights (M->O)
        /// </summary>
        /// <param name="oldWeights">Middle weights</param>
        /// <param name="oldNeurons">Middle neurons</param>
        /// <param name="newNeurons">Output neurons</param>
        /// <param name="biases">Output biases</param>
        public static void SumWeights(double[,] oldWeights, double[,] oldNeurons, double[] newNeurons, double[] biases) //нахождение новых нейронов (middle -> output)
        {
            for (int i = 0; i < newNeurons.GetLength(0); i++)
            {
                double temp = 0;
                for (int j = 0; j < oldNeurons.GetLength(1); j++)
                    temp += oldWeights[j, i] * oldNeurons[oldNeurons.GetLength(0) - 1, j];
                temp += biases[i];
                newNeurons[i] = Tanh(temp);
            }
        }

        /// <summary>
        /// Write array to input neurons
        /// </summary>
        /// <param name="data">Data.</param>
        public void WriteToNN(double[] data)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (inputNeurons != null && inputNeurons.Length == data.Length)
                for (int i = 0; i < inputNeurons.Length; i++)
                    inputNeurons[i] = data[i];
            else
                Send("NeuralNetwork.WriteToNN>The size of the neuron array and the data array do not match, it is impossible to write data", MessageType.error);
        }

        /// <summary>
        /// Forward propagation algorithm
        /// </summary>
        /// <param name="input">User input</param>
        public void ForwardPropagation(double[] input)
        {
            if (!Initialized) return;

            WriteToNN(input);

            SumWeights(inputWeights, inputNeurons, middleNeurons, MiddleBias);

            for (int l = 0; l < middleWeights.Length; l++)
                SumWeights(middleWeights[l], middleNeurons, MiddleBias, l);

            SumWeights(outputWeights, middleNeurons, outputNeurons, OutputBias);
        }

        /// <summary>
        /// Forward propagation algorithm with dropout
        /// </summary>
        /// <param name="input">User input</param>
        /// <param name="dropOutMatrix">DropOut Matrix</param>
        public void ForwardPropagation(double[] input, float[,] dropOutMatrix)
        {
            if (!Initialized) return;

            WriteToNN(input);

            SumWeights(inputWeights, inputNeurons, middleNeurons, MiddleBias);
            for (int i = 0; i < middleNeurons.GetLength(1); i++)
                middleNeurons[0, i] *= dropOutMatrix[0, i];

            for (int l = 0; l < middleWeights.Length; l++)
            {
                SumWeights(middleWeights[l], middleNeurons, MiddleBias, l);
                for (int j = 0; j < middleNeurons.GetLength(1); j++)
                    middleNeurons[l + 1, j] *= dropOutMatrix[l + 1, j];
            }

            SumWeights(outputWeights, middleNeurons, outputNeurons, OutputBias);
        }

        /// <summary>
        /// Checks whether the neural network's core variables have been created.
        /// </summary>
        /// <returns>If neural network isn't null, returns true</returns>
        [MemberNotNullWhen(true, nameof(MiddleBias), nameof(OutputBias),
                              nameof(inputWeights), nameof(outputWeights),
                              nameof(middleWeights), nameof(inputNeurons),
                              nameof(outputNeurons), nameof(middleNeurons))]
        public bool Initialized
        {
            get
            {
                return MiddleBias != null
                    && OutputBias != null
                    && inputWeights != null
                    && outputWeights != null
                    && middleWeights != null
                    && inputNeurons != null
                    && outputNeurons != null
                    && middleNeurons != null
                    && !IsDisposed;
            }
        }

        /// <summary>
        /// Destroys all neural network data from memory and returns resources to the system
        /// </summary>
        public static void UnloadNeuralNetwork() => GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);

        #region DisposeSupport

        private bool _disposed;

        /// <summary>
        /// Neural network disposed?
        /// </summary>
        public bool IsDisposed => _disposed;

        /// <summary>
        /// Dispose Neural Network
        /// </summary>
        public void Dispose()
        {
            if (IsDisposed) return;

            _disposed = true;

            MiddleBias = null;
            OutputBias = null;
            inputWeights = null;
            outputWeights = null;
            middleWeights = null;
            inputNeurons = null;
            outputNeurons = null;
            middleNeurons = null;
            educationArray = null;
        }
        #endregion
        #region CloneableSupport
        /// <summary>
        /// Creates an exact clone of the weights of this neural network
        /// </summary>
        /// <returns>Deep copy</returns>
        public object Clone()
        {
            if (!Initialized) throw new NullReferenceException();

            NeuralNetwork clone = new(param)
            {
                inputWeights = new double[inputNeurons.Length, middleNeurons.GetLength(0)],
                middleWeights = new double[param.layers - 3][,],
                outputWeights = new double[middleNeurons.GetLength(0), outputNeurons.Length],
                MiddleBias = new double[middleNeurons.GetLength(0), middleNeurons.GetLength(1)],
                OutputBias = new double[outputNeurons.Length]
            };

            Initialization.CreateMiddleWeights(middleWeights, middleNeurons.GetLength(0));

            clone.param = param;

            for (int inputNeuron = 0; inputNeuron < inputNeurons.Length; inputNeuron++)
                for (int middleNeuron = 0; middleNeuron < middleNeurons.GetLength(0); middleNeuron++)
                    clone.inputWeights[inputNeuron, middleNeuron] = inputWeights[inputNeuron, middleNeuron];

            for (int layer = 0; layer < param.layers - 3; layer++)
                for (int middleNeuron = 0; middleNeuron < middleNeurons.GetLength(0); middleNeuron++)
                    for (int middleNeuron2 = 0; middleNeuron2 < middleNeurons.GetLength(1); middleNeuron2++)
                        clone.middleWeights[layer][middleNeuron, middleNeuron2] = middleWeights[layer][middleNeuron, middleNeuron2];

            for (int middleNeuron = 0; middleNeuron < middleNeurons.GetLength(0); middleNeuron++)
                for (int outputNeuron = 0; outputNeuron < outputNeurons.Length; outputNeuron++)
                    clone.outputWeights[middleNeuron, outputNeuron] = outputWeights[middleNeuron, outputNeuron];

            for (int middleNeuron = 0; middleNeuron < middleNeurons.GetLength(0); middleNeuron++)
                for (int middleNeuron2 = 0; middleNeuron2 < middleNeurons.GetLength(1); middleNeuron2++)
                    clone.MiddleBias[middleNeuron, middleNeuron2] = MiddleBias[middleNeuron, middleNeuron2];

            for (int outputNeuron = 0; outputNeuron < outputNeurons.Length; outputNeuron++)
                clone.OutputBias[outputNeuron] = OutputBias[outputNeuron];

            return clone;
        }
        #endregion
    }
}
