/* 
    RogerHubEngine
    *****************
    *Emotion Corp ;)*
    *****************
    Copyright 2025-2026 Emotion Corp.
*/

using RogerHubEngine.Engine.UI;
using RogerHubEngine.RogerCore.Utils;
using static RogerHubEngine.Engine.UI.CUI;

namespace RogerHubEngine.Engine.RogerCore
{
    /* 
Yocto Roger ;)
*****************
*Emotion Corp ;)*
*****************
Copyright 2025-2026 Emotion Corp.
    Internal weights lib
*/

    /// <summary>
    /// Class for initializing arrays of weights
    /// </summary>

    public class Initialization()
    {
        /// <summary>
        /// Creates an array of middle weights.
        /// </summary>
        /// <param name="weights">Array of middle weights</param>
        /// <param name="size">Size of array</param>
        public static void CreateMiddleWeights(float[][,] weights, int size)
        {
            for (int i = 0; i < weights.Length; i++)
                weights[i] = new float[size, size];
        }

        /// <summary>
        /// Xavier Uniform method for two-dimensional weight arrays
        /// </summary>
        /// <param name="weights">Array of weights</param>

        public static void Init(float[,] weights)
        {
            float limit = (float)Math.Sqrt(6 / (weights.GetLength(0) * 1.0 + weights.GetLength(1) * 1.0));

            for (int i = 0; i < weights.GetLength(0); i++)
                for (int j = 0; j < weights.GetLength(1); j++)
                    weights[i, j] = RogerMath.rand.NextSingle() * limit * 2 - limit;
        }

        /// <summary>
        /// Xavier Uniform method an array of two-dimensional weight arrays (suitable for middle layers)
        /// </summary>
        /// <param name="weights">Array of weights</param>

        public static void Init(float[][,] weights)
        {
            if (weights.Length > 0)
            {
                for (int i = 0; i < weights.Length; i++)
                {
                    float limit = (float)Math.Sqrt(6 / (weights[i].GetLength(0) * 1.0 + weights[i].GetLength(1) * 1.0));

                    for (int j = 0; j < weights[i].GetLength(0); j++)
                        for (int k = 0; k < weights[i].GetLength(1); k++)
                            weights[i][j, k] = RogerMath.rand.NextSingle() * limit * 2 - limit;
                }
            }
        }
    }
}
