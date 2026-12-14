using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubConsoleMenu
{
    public interface IConsoleMenuItem
    {
        public string Input { get; set; }
        public MenuBase Menu { get; set; }
        public string Description { get; set; }

    }
}
