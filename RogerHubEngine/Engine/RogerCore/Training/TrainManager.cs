/* 
    RogerHubEngine
    *****************
    *Emotion Corp ;)*
    *****************
    Copyright 2025-2026 Emotion Corp.
*/

// Test new Training System! v2.0

namespace RogerHubEngine.Engine.RogerCore.Training
{
    /// <summary>
    /// The primary training class, responsible for the successful training of neural networks using any of the available methods.
    /// </summary>
    public static class TrainManager
    {
        /// <summary>
        /// Trains the neural network using the selected method.
        /// </summary>
        /// <param name="NN">Neural Network</param>
        /// <param name="method">Training method</param>
        public static void Educate(NeuralNetwork NN, ITrainingMethod method)
        {
            if (!NN.Initialized || NN.educationArray == null) return;

            //Initialization
            method.Initialization();

            double[] input = new double[NN.inputNeurons.Length];
            double[] output = new double[NN.outputNeurons.Length];
            double[] target = new double[NN.outputNeurons.Length];

            for (int i = 0; i < NN.param.passes; i++)
            {
                //PreStep
                method.PreStep();

                for (int scenario = 0; scenario < NN.educationArray.GetLength(0); scenario++)
                {
                    //preparing new training data
                    for (int inputNeuron = 0; inputNeuron < NN.inputNeurons.Length; inputNeuron++)
                        input[inputNeuron] = NN.educationArray[scenario, inputNeuron];

                    NN.ForwardPropagation(input, NN.DropOutMask);

                    for (int outputNeuron = 0; outputNeuron < NN.outputNeurons.Length; outputNeuron++)
                    {
                        target[outputNeuron] = NN.educationArray[scenario, NN.inputNeurons.Length + outputNeuron];
                        output[outputNeuron] = NN.outputNeurons[outputNeuron];
                    }

                    //Education Step
                    method.Step(input, output, target);
                }

                //PostStep
                method.PostStep();
            }
        }
    }
}