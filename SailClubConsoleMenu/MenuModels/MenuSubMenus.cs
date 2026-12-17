using SailClubClassLibrary.Models;
using SailClubConsoleMenu;
using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;


namespace SailClubConsoleMenu.MenuModels
{
    public class MenuSubmenus : MenuBase
    {

        private Dictionary<string,MenuBase> _menuItems;

        public MenuSubmenus(Dictionary<string,MenuBase> menuItems, string menuName) :base(menuName)
        { 
            _menuItems = menuItems;
            _menuName = menuName;
        }

        public override void PrintMenu(string header)
        {

            Console.WriteLine(header);
            foreach (KeyValuePair<string,MenuBase> kvp in _menuItems)
            {
                string text = kvp.Key + ". " + kvp.Value.MenuName; 
                Console.WriteLine(text);
            }
            Console.WriteLine("q for at afslutte");
        }


       
        public override void RunMenu(string header)
        {
            string localHeader = header + " > " + _menuName;
            bool quit = false;
            while (!quit)
            {
                Console.Clear();
                PrintMenu(localHeader);
                string userInput = ReadUserInput();
                

                foreach (KeyValuePair<string,MenuBase> kvp in _menuItems)
                {
                    if (userInput == kvp.Key)
                    {
                        kvp.Value.RunMenu(localHeader);
                        break;
                    }
                }
                if (userInput == "q")
                {
                    quit = true;
                }
            }

        }

    }
}