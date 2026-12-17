using EksamensProjekt.SailClubConsoleMenu.Helpers;
using Microsoft.VisualBasic.FileIO;
using SailClubConsoleMenu;
using SailClubConsoleMenu.Helpers;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace SailClubConsoleMenu.MenuModels
{
    public class MenuInstanceCreation : MenuBase
    {

        #region Instance Fields
        private Type _objectType;
        private Delegate _repositoryAddMethod;
        #endregion

        public MenuInstanceCreation(Type objectType, Delegate repositoryAddMethod, string menuName) : base(menuName)
        {
            _objectType = objectType;
            _repositoryAddMethod = repositoryAddMethod;

        }


        public override void PrintMenu(string header)
        {

            Console.WriteLine(header);
            
            Console.WriteLine("q for at anullere");
            Console.WriteLine("---------------------------------------------");
        }

        public override void RunMenu(string header)
        {
            string localheader = header + " > "+ _menuName;

            //get constructor, find its parameters
            var constructorParameters = ReflectionMethods.GetConstructorOfClass(_objectType).GetParameters();
            int fieldsCount = constructorParameters.Length;
            object[] instanceData = new object[fieldsCount];
            
            //set a flag to keep track if the user wants to quit
            //and count how many parameters we have filled in so far
            int fieldsFilledOut = 0;
            bool quit = false;

            while (!quit && fieldsFilledOut<fieldsCount)
            {
                Console.Clear();
                PrintMenu(localheader);

                Type fieldType = constructorParameters[fieldsFilledOut].ParameterType;
                string variableName = ConsoleApplicationHelpers.ParsePropertyNameIntoReadAble(constructorParameters[fieldsFilledOut].Name);
                if (fieldType == typeof(int))
                {
                    Console.WriteLine($"Indtast {variableName}");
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
                    Console.WriteLine($"Indtast {variableName}");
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
                    Console.WriteLine($"Indtast (Ja: y eller Nej: n) for {variableName}");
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
