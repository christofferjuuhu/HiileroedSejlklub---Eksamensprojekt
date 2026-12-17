using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubConsoleMenu.MenuModels
{
    public class MenuFunctionCall : MenuBase
    {
        #region Instance Fields
        private Action _action;
        #endregion

        public MenuFunctionCall(Action action, string menuName) : base(menuName)
        { 
        _action= action;
        }

        public override void PrintMenu(string header)
        {
          
        }

        public override void RunMenu(string header)
        {
            _action.Invoke();
        }
    }
}
