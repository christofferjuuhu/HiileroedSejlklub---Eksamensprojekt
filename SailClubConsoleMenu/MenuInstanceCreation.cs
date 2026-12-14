using Microsoft.VisualBasic.FileIO;
using SailClubConsoleMenu.Helpers;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace SailClubConsoleMenu
{
    public class MenuInstanceCreation : MenuBase
    {

        #region Instance Fields
        private Type _objectType;
        private Delegate _repositoryAddMethod;
        #endregion

        public MenuInstanceCreation(string depthDescription, Type objectType, Delegate repositoryAddMethod)
        {
            _depthDescription = depthDescription;
            _objectType = objectType;
            _repositoryAddMethod = repositoryAddMethod;

        }


        public override void PrintMenu(string depthDescription)
        {

            Console.WriteLine(depthDescription);
            
            Console.WriteLine("q for at anullere");
            Console.WriteLine("---------------------------------------------");
        }

        public override void RunMenu(string currentDepthDescription)
        {
            string localDepthDescription = currentDepthDescription +" > "+ _depthDescription;
            var constructorParameters = ReflectionMethods.GetConstructorOfClass(_objectType).GetParameters();
            int fieldsCount = constructorParameters.Length;
            object?[] instanceData = new object?[fieldsCount];
            int fieldsFilledOut = 0;
            bool quit = false;

            while (!quit && fieldsFilledOut<fieldsCount)
            {
                Console.Clear();
                PrintMenu(localDepthDescription);

                Type fieldType = constructorParameters[fieldsFilledOut].ParameterType;

                if (fieldType == typeof(int))
                {
                    Console.WriteLine($"Indtast {constructorParameters[fieldsFilledOut].Name}");
                    string? userInput = ReadUserInput();
                    int val;
                    if (int.TryParse(userInput, out val))
                    {
                        instanceData[fieldsFilledOut] = val;
                        fieldsFilledOut++;
                        Console.Clear();
                        continue;
                    }
                    if (userInput == "q")
                    {
                        quit = true;
                    }
                }

                if (fieldType == typeof(string))
                {
                    Console.WriteLine($"Indtast {constructorParameters[fieldsFilledOut].Name}");
                    string? userInput = ReadUserInput();
                    if (userInput == "q")
                    {
                        quit = true;
                    }
                    instanceData[fieldsFilledOut] = userInput;
                    fieldsFilledOut++;
                    Console.Clear();
                    continue;
                   
                }

                if (fieldType == typeof(bool))
                {
                    Console.WriteLine($"Indtast (y/n) for {constructorParameters[fieldsFilledOut].Name}");
                    string? userInput = ReadUserInput();
                    if (userInput == "y")
                    {
                        instanceData[fieldsFilledOut] = true;
                        fieldsFilledOut++;
                        Console.Clear();
                        continue;
                    }
                    if (userInput == "n")
                    {
                        instanceData[fieldsFilledOut] = false;
                        fieldsFilledOut++;
                        Console.Clear();
                        continue;
                    }

                    if (userInput == "q")
                    {
                        quit = true;
                    }

                }

                Console.Clear();


            }
            if (!quit)
            {
                ObjectFactory.CreateInstance(_objectType, _repositoryAddMethod, instanceData);
            }
        }
    }
}
