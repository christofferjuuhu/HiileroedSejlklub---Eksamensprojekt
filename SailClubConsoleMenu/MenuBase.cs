using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubConsoleMenu
{
    public abstract class MenuBase
    {
        #region Instance Fields
        protected string _menuName="";
        #endregion


        #region Methods
        public abstract void RunMenu(string menuName);
        public abstract void PrintMenu(string menuName);

       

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
