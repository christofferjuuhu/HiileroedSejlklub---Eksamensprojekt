using SailClubClassLibrary.Models;
using static System.Net.Mime.MediaTypeNames;


namespace SailClubConsoleMenu
{
    public class Menu : MenuBase
    {

        private List<ConsoleMenuItem> _menuItems;

        public Menu(List<ConsoleMenuItem> menuItems, string depthDescription)
        { 
            _menuItems = menuItems;
            _depthDescription = depthDescription;
        }

        public override void PrintMenu(string currentDepthDescription)
        {

            Console.WriteLine(currentDepthDescription+_depthDescription);
            foreach (ConsoleMenuItem cmi in _menuItems)
            {
                string text = cmi.Input + ". " + cmi.Description; 
                Console.WriteLine(text);
            }
            Console.WriteLine("q for at afslutte");
        }


       
        public override void RunMenu(string currentDepthDescription)
        {
            bool quit = false;
            while (!quit)
            {
                PrintMenu(currentDepthDescription);
                string userInput = ReadUserInput();
                Console.Clear();

                foreach (ConsoleMenuItem cmi in _menuItems)
                {
                    if (userInput == cmi.Input)
                    {
                        cmi.Menu.RunMenu(currentDepthDescription);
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