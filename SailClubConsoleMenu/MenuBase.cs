using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubConsoleMenu
{
    public abstract class MenuBase
    {
        //protected instance fields, to allow child classes to use them
        #region Instance Fields
        protected string _depthDescription="";
        #endregion


        #region Methods
        public abstract void RunMenu(string currentDepthDescription);
        public abstract void PrintMenu(string currentDepthDescription);

       

        public string ReadUserInput()
        {
            string? input = Console.ReadLine();
            if (input == null)
            {
                return ReadUserInput();
            }

            return input.ToLower();
        }
        #endregion
    }
}
