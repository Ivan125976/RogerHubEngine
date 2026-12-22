using RogerHubEngine.Engine.RogerCore;

public interface ITrainingMethod
{
    void Initialization();

    /// <summary>
    /// Learning step
    /// </summary>
    /// <param name="input">Input data</param>
    /// <param name="output">Neural Network output</param>
    /// <param name="target">Expected response from the neural network</param>
    void Step(float[] input, float[] output, float[] target);

    /// <summary>
    /// Code executed before a training step
    /// </summary>
    void PreStep();

    /// <summary>
    /// Code executed after a training step is completed
    /// </summary>
    void PostStep();
}

