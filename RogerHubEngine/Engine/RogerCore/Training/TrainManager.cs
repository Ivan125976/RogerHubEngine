/* 
    RogerHubEgnine
    *****************
    *Emotion Corp ;)*
    *****************
    Copyright 2025-2026 Emotion Corp.
*/

namespace RogerHubEngine.Engine.RogerCore.Training
{
    public class TrainManager
    {
        public void Educate(NeuralNetwork NN, EducationMethods method)
        {
            if (method == EducationMethods.MLPTrainingStandart)
            {
                MLPTrainingStandart train = new(NN);
                train.Education(NN, NN.param);
            }
        }
    }

    public enum EducationMethods
    {
        MLPTrainingStandart,
        MLPTrainingRMS,
    }
}