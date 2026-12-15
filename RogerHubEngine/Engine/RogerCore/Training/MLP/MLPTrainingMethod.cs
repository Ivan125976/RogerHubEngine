using RogerHubEngine.Client;
using System.Diagnostics.CodeAnalysis;

namespace RogerHubEngine.Engine.RogerCore.Training.MLP
{
    /// <summary>
    /// The base class that must be inherited for all MLP training methods
    /// </summary>
    public abstract class MLPTrainingMethod : ITrainingMethod
    {
        private NeuralNetwork Nn { get; set; } = null!;

        /// <summary>
        /// Indicates whether the method has been initialized for a specific neural network.
        /// </summary>
        public bool Initialized;

        /// <summary>
        /// Link to the neural network to which the training will be applied
        /// </summary>
        public NeuralNetwork NN
        {
            get
            {
                return Nn;
            }

            set
            {
                if (value == null
                    || value == Nn
                    || !value.Initialized) return;

                Initialized = false;

                Nn = value;
            }
        }

        /// <summary>
        /// Calculating the variables required to continue training based on a provided neural network
        /// </summary>
        /// <exception cref="ArgumentNullException">If the neural network fails to initialize, the operation will be aborted.</exception>
        public virtual void Initialization()
        {
            if (Initialized) return;

            if (!NN.Initialized)
                throw new ArgumentException("Neural network isn't initialized.");

            Initialized = true;
        }

        /// <inheritdoc/>
        public abstract void Step(double[] input, double[] output, double[] target);

        /// <inheritdoc/>
        public abstract void PreStep();

        /// <inheritdoc/>
        public abstract void PostStep();
    }
}