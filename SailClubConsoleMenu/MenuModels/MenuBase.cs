using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubConsoleMenu.MenuModels
{
    public abstract class MenuBase
    {
        #region Instance Fields
        protected string _menuName;
        #endregion

        #region Properties
        public string MenuName { get { return _menuName; } }
        #endregion


        #region Methods
        public MenuBase(string menuName)
        { 
        _menuName = menuName;
        }


        public abstract void RunMenu(string header);
        public abstract void PrintMenu(string header);

       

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
