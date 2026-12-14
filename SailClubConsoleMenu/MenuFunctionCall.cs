using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubConsoleMenu
{
    public class MenuFunctionCall : MenuBase
    {
        #region Instance Fields
        private Action _action;
        #endregion

        public MenuFunctionCall(Action action)
        { 
        _action= action;
        }

        public override void PrintMenu(string currentDepthDescription)
        {
           //
        }

        public override void RunMenu(string currentDepthDescription)
        {
            _action.Invoke();
        }
    }
}
