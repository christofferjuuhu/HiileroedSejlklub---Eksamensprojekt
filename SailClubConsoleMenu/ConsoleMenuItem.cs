using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubConsoleMenu
{
    public class ConsoleMenuItem
    {
        public string Input { get; set; }
        public Action MenuItemAction { get; set; }
        public string Description { get; set; }

        public ConsoleMenuItem(string input, Action action, string description)
        {
            Input = input;
            MenuItemAction = action;
            Description = description;
        }


    }
}
