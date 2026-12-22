/* 
    RogerHubEngine
    *****************
    *Emotion Corp ;)*
    *****************
    Copyright 2025-2026 Emotion Corp.
*/

namespace RogerHubEngine.Engine.RogerCore
{
    /// <summary>
    /// Provides activation functions and their derivatives used by neural networks.
    /// </summary>
    public static class ActivationFunc
    {
        /// <summary>
        /// Applies the specified activation function to the input value.
        /// </summary>
        /// <param name="value">The input value to process.</param>
        /// <param name="type">The type of activation function to apply.</param>
        /// <returns>The result of applying the activation function.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown when the specified activation type is unknown.
        /// </exception>
        public static float ApplyFunction(float value, ActivationType type)
        {
            switch (type)
            {
                case ActivationType.Identity:
                    return value;
                case ActivationType.BinaryStep:
                    return value < 0 ? 0 : 1;
                case ActivationType.SoftStep:
                    return 1.0f / (1.0f + (float)Math.Exp(-value));
                case ActivationType.Tanh:
                    return (float)Math.Tanh(value);
                default:
                    throw new ArgumentException($"Unknown activation type: {type}");
            }
        }

        /// <summary>
        /// Calculates the derivative of the specified activation function
        /// at the given input value.
        /// </summary>
        /// <param name="input">The input value at which to calculate the derivative.</param>
        /// <param name="type">The type of activation function whose derivative is calculated.</param>
        /// <returns>The derivative of the specified activation function at the input value.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown when the specified activation type is unknown.
        /// </exception>
        public static float Derivative(float input, ActivationType type)
        {
            float a;
            switch (type)
            {
                case ActivationType.Identity:
                    return 1.0f;
                case ActivationType.BinaryStep:
                    return 0;
                case ActivationType.SoftStep:
                    a = ApplyFunction(input, type);
                    return a * (1.0f - a);
                case ActivationType.Tanh:
                    a = ApplyFunction(input, type);
                    return 1.0f - a * a;
                default:
                    throw new ArgumentException($"Unknown activation type: {type}");
            }
        }
    }

    /// <summary>
    /// Defines the activation functions supported by the neural network.
    /// </summary>
    public enum ActivationType : byte
    {
        /// <summary>
        /// Identity activation function. Returns the input value unchanged.
        /// </summary>
        Identity,

        /// <summary>
        /// Binary step activation function. Returns 0 for negative inputs
        /// and 1 for non-negative inputs.
        /// </summary>
        BinaryStep,

        /// <summary>
        /// Logistic sigmoid activation function. Maps input values to the range (0, 1).
        /// </summary>
        SoftStep,

        /// <summary>
        /// Hyperbolic tangent activation function. Maps input values to the range (-1, 1).
        /// </summary>
        Tanh
    }
}