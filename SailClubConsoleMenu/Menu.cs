using SailClubClassLibrary.Models;
using static System.Net.Mime.MediaTypeNames;


namespace SailClubConsoleMenu
{
    public class Menu
    {
        public Menu(List<ConsoleMenuItem> menuItems, string depthDescription)
        { 
        _menuItems = menuItems;
            _depthDescription = depthDescription;
        }
        private string _depthDescription;
        private List<ConsoleMenuItem> _menuItems;
        //= new List<ConsoleMenuItem>
        //{ 
        //new ConsoleMenuItem("t",()=>TestMenuItem(), "Test menu item?"),
        //new ConsoleMenuItem("q",()=>QuitMenuItem(), "Afslut program")
        //};

        public void PrintMenu(string currentDepthDescription)
        {

            Console.WriteLine(currentDepthDescription+_depthDescription);
            foreach (ConsoleMenuItem cmi in _menuItems)
            {
                string text = cmi.Input + ". " + cmi.Description; 
                Console.WriteLine(text);
            }
            Console.WriteLine("q for at afslutte");
        }


        public static string ReadUserInput()
        {
           string? input = Console.ReadLine();
            if (input == null)
            {
                return ReadUserInput();
            }

            return input.ToLower();
        }
        public void RunMenu(string currentDepthDescription)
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
                        cmi.MenuItemAction();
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