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


       
        public override void RunMenu(string currentDepthDescription)
        {
            string localDepthDescription = currentDepthDescription  + " > " + _depthDescription;
            bool quit = false;
            while (!quit)
            {
                PrintMenu(localDepthDescription);
                string userInput = ReadUserInput();
                Console.Clear();

                foreach (ConsoleMenuItem cmi in _menuItems)
                {
                    if (userInput == cmi.Input)
                    {
                        cmi.Menu.RunMenu(localDepthDescription);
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