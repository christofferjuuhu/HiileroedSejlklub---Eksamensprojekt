using SailClubClassLibrary.Models;
using static System.Net.Mime.MediaTypeNames;


namespace SailClubConsoleMenu
{
    public class Menu : MenuBase
    {

        private List<ConsoleMenuItem> _menuItems;

        public Menu(List<ConsoleMenuItem> menuItems, string menuName)
        { 
            _menuItems = menuItems;
            _menuName = menuName;
        }

        public override void PrintMenu(string depthDescription)
        {

            Console.WriteLine(depthDescription);
            foreach (ConsoleMenuItem cmi in _menuItems)
            {
                string text = cmi.Input + ". " + cmi.Description; 
                Console.WriteLine(text);
            }
            Console.WriteLine("q for at afslutte");
        }


       
        public override void RunMenu(string currentMenu)
        {
            string localMenuName = currentMenu  + " > " + _menuName;
            bool quit = false;
            while (!quit)
            {
                PrintMenu(localMenuName);
                string userInput = ReadUserInput();
                Console.Clear();

                foreach (ConsoleMenuItem cmi in _menuItems)
                {
                    if (userInput == cmi.Input)
                    {
                        cmi.Menu.RunMenu(localMenuName);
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