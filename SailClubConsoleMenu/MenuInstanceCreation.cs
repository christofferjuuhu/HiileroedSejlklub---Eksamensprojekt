using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace SailClubConsoleMenu
{
    public class MenuInstanceCreation : MenuBase
    {
        private ParameterInfo[] _objectConstructorParameters;

        public MenuInstanceCreation(string depthDescription, Type objectType)
        {
            
            _depthDescription = depthDescription;
            _objectConstructorParameters = objectType.GetConstructors().First().GetParameters();

        }


        public override void PrintMenu(string currentDepthDescription)
        {

            Console.WriteLine(currentDepthDescription + _depthDescription);
            foreach (var param in _objectConstructorParameters)
            {

                Console.WriteLine(param.ParameterType);
            }
            Console.WriteLine("q for at afslutte");
        }

        public override void RunMenu(string currentDepthDescription)
        {
            bool quit = false;
            while (!quit)
            {
                PrintMenu(currentDepthDescription);
                string userInput = ReadUserInput();
                Console.Clear();

                //foreach (ConsoleMenuItem cmi in _menuItems)
                //{
                //    if (userInput == cmi.Input)
                //    {
                //        cmi.MenuItemAction();
                //        break;
                //    }
                //}
              

                if (userInput == "q")
                {
                    quit = true;
                }
            }
        }
    }
}
