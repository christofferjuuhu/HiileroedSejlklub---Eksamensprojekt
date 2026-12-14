using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubConsoleMenu
{
    public class ConsoleMenuItem
    {
        public string Input { get; set; }
        public MenuBase Menu { get; set; }
        public string Description { get; set; }

        public ConsoleMenuItem(string input, MenuBase action, string description)
        {
            Input = input;
            Menu = action;
            Description = description;
        }


    }
}
