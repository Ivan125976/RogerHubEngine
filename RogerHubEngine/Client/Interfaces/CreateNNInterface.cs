/* 
    RogerHubEngine
    *****************
    *Emotion Corp ;)*
    *****************
    Copyright 2025-2026 Emotion Corp.
*/

using MemoryPack;
using RogerHubEngine.Engine.RogerCore;
using RogerHubEngine.Engine.RogerCore.Training;
using RogerHubEngine.Engine.RogerCore.Training.MLP;
using RogerHubEngine.Engine.UI;
using System.Globalization;
using static RogerHubEngine.Engine.UI.CUI;

namespace RogerHubEngine.Client.Interfaces
{
    internal class CreateNNInterface
    {
        public static void StartAI(int mode, Parameters param)
        {
            NeuralNetwork newNeuralNetwork = new(param);

            Console.WriteLine("StartAI in mode " + mode);
            switch (mode)
            {
                case 0:
                    if (!File.Exists(param.knowledgeFile))
                    {
                        Send("I can't find the training file! Please enter the path to it, in the settings", MessageType.error);
                        return;
                    }

                    if (param.rms_enabled && param.learningRate > 0.005 && param.layers < 6)
                    {
                        Send("I'm afraid the learning rate is too high for RMS", MessageType.warning);
                        Console.WriteLine("Do you want to continue? (Y/N)");
                        ConsoleKeyInfo key = Console.ReadKey(true);
                        if (key.KeyChar.ToString().Equals("n", StringComparison.CurrentCultureIgnoreCase))
                            return;
                    }

                    Console.Write("Setting up education array and reading knowledge...");

                    string[] parsedString, splitingSecond, allLines;
                    float[] output;
                    int[] input;
                    int length;

                    try
                    {
                        allLines = File.ReadAllLines(param.knowledgeFile);

                        parsedString = allLines[0].Split(' ');
                        input = IO.StringToIntArray(IO.SplitString(parsedString[0], ';'));
                        splitingSecond = parsedString[1].Split(';');
                        output = new float[splitingSecond.Length];
                        for (int j = 0; j < splitingSecond.Length; j++)
                            output[j] = Convert.ToSingle(splitingSecond[j], CultureInfo.InvariantCulture);
                        length = input.Length + output.Length;

                        param.inputNeuronsCount = input.Length;
                        param.outputNeuronsCount = output.Length;
                    }
                    catch (Exception)
                    {
                        Send("Your training file is corrupted or is not in our format.", MessageType.error);
                        return;
                    }

                    Console.CursorVisible = false;
                    Send("Everything is ready to create Roger!");

                    newNeuralNetwork.educationArray = new float[allLines!.Length, length];

                    for (int i = 0; i < allLines.Length; i++)
                    {
                        parsedString = allLines[i].Split(' ');
                        input = IO.StringToIntArray(IO.SplitString(parsedString[0], ';'));
                        splitingSecond = parsedString[1].Split(';');
                        for (int j = 0; j < input.Length; j++)
                            newNeuralNetwork.educationArray[i, j] = input[j];
                        for (int j = 0; j < splitingSecond.Length; j++)
                            output![j] = Convert.ToSingle(splitingSecond[j], CultureInfo.InvariantCulture);
                        for (int j = 0; j < splitingSecond.Length; j++)
                            newNeuralNetwork.educationArray[i, j + input.Length] = output![j];
                    }

                    for (int i = 0; i < newNeuralNetwork.educationArray.GetLength(0); i++)
                    {
                        for (int j = 0; j < newNeuralNetwork.educationArray.GetLength(1); j++)
                            Console.Write(newNeuralNetwork.educationArray[i, j] + " ");
                        Console.WriteLine();
                    }

                    Send("done");
                    Console.Write("Initializing memory for Roger..."); //TODO: переделать этот ужас
                    newNeuralNetwork.inputNeurons = new float[param.inputNeuronsCount];
                    newNeuralNetwork.middleNeurons = new float[param.layers - 2, param.middleNeuronsCount];
                    newNeuralNetwork.outputNeurons = new float[param.outputNeuronsCount];
                    newNeuralNetwork.inputWeights = new float[param.inputNeuronsCount, param.middleNeuronsCount];
                    newNeuralNetwork.middleWeights = new float[param.layers - 3][,];
                    newNeuralNetwork.outputWeights = new float[param.middleNeuronsCount, param.outputNeuronsCount];
                    newNeuralNetwork.MiddleBias = new float[param.layers - 2, param.middleNeuronsCount];
                    newNeuralNetwork.OutputBias = new float[param.outputNeuronsCount];
                    newNeuralNetwork.param = param;
                    Send("done");
                    Console.Write("Initialization weights...");
                    Initialization.Init(newNeuralNetwork.inputWeights);
                    Initialization.CreateMiddleWeights(newNeuralNetwork.middleWeights, param.middleNeuronsCount);
                    Initialization.Init(newNeuralNetwork.middleWeights);
                    Initialization.Init(newNeuralNetwork.outputWeights);
                    Send("done");
                    Send("Initialization complete", MessageType.message);
                    Console.Write("Education...");
                    DrawLine(ConsoleColor.DarkRed, "Creating your Roger, please wait :D", DateTime.Now.Date.ToString("dd/MM/yyyy"));
                    Console.WriteLine();
                    //Progressbar educationStatus = new(ConsoleColor.DarkGreen, 20, Console.CursorLeft, Console.CursorTop);

                    TrainManager.Educate(newNeuralNetwork, new MLPTrainingStandard() { NN = newNeuralNetwork });

                    Send("\nEducation Complete");

                    Console.Write("StartAI finish");
                    newNeuralNetwork.rogerIsCreated = true;
                    break;

                case 1:
                    Console.Write("Enter an absolute path to your .roger2 file\nSTRING> ");
                    string? userInput = Console.ReadLine();
                    if (userInput is string inputChecked && !string.IsNullOrEmpty(userInput))
                    {
                        Console.WriteLine("Loading your Roger... please wait :D");
                        try
                        {
                            if (File.Exists(inputChecked))
                            {
                                IO.InitNeuralNetwork(IO.LoadNeuralNetworkStateFromBin(inputChecked), newNeuralNetwork, param);
                                newNeuralNetwork.rogerIsCreated = true;
                            }
                            else if (File.Exists(inputChecked + ".roger2"))
                            {
                                IO.InitNeuralNetwork(IO.LoadNeuralNetworkStateFromBin(inputChecked + ".roger2"), newNeuralNetwork, param);
                                newNeuralNetwork.rogerIsCreated = true;
                            }
                        }
                        catch (MemoryPackSerializationException e)
                        {
                            Send("Error loading your roger! X( : \n", MessageType.error);
                            Send(e.Message, MessageType.error);
                        }
                    }
                    else
                    {
                        Send("Incorrect input (-_0)", MessageType.error);
                        Send("Maybe file that you entered, doesn't exists, please check it and retry");
                    }
                    Console.Write("StartAI finish");
                    break;
            }

            Console.WriteLine("Hello! I'm Roger, the neuron network from Emotion!");
            Thread.Sleep(3000);
            if (newNeuralNetwork.rogerIsCreated)
                NNManualInterface.StartInterface(newNeuralNetwork, param);
        }
    }
}
