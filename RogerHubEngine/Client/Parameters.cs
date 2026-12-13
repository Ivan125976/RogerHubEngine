/* 
    RogerHubEgnine
    *****************
    *Emotion Corp ;)*
    *****************
    Copyright 2025-2026 Emotion Corp.
*/

using RogerHubEngine.Engine.RogerCore;
using MemoryPack;

namespace RogerHubEngine.Client
{
    /// <summary>
    /// contains all RogerHubEngine parameters
    /// </summary>
    [MemoryPackable]
    public partial class Parameters
    {
        /// <summary>
        /// Number of passes during training on training data
        /// </summary>
        public int passes = 10000;

        /// <summary>
        /// The coefficient of change of weights and biases of the neural network.
        /// </summary>
        public float learningRate = 0.01f;

        /// <summary>
        /// The percentage of response of the built-in DropOut subsystem during neural network training
        /// </summary>
        public float DropOutPercent = 8.0f;

        /// <summary>
        /// The path to the neural network's knowledge base on which it will need to be trained
        /// </summary>
        public string knowledgeFile = string.Empty;

        /// <summary>
        /// The path to the finished neural network, sealed in a file
        /// </summary>
        public string roger2 = string.Empty;

        /// <summary>
        /// Number of input neurons
        /// </summary>
        public int inputNeuronsCount = 8;

        /// <summary>
        /// Number of middle neurons
        /// </summary>
        public int middleNeuronsCount = 12;

        /// <summary>
        /// Number of output neurons
        /// </summary>
        public int outputNeuronsCount = 8;

        /// <summary>
        /// Number of layers in a neural network
        /// </summary>
        public int layers = 4;

        /// <summary>
        /// Type of activation function
        /// </summary>
        public ActivationType activationType = ActivationType.Tanh;

        /// <summary>
        /// Cache Management in RMS Optimization
        /// </summary>
        public float rms_decay = 0.95f;

        /// <summary>
        /// RMS Optimization Switch
        /// </summary>
        public bool rms_enabled = false;
    }
}
