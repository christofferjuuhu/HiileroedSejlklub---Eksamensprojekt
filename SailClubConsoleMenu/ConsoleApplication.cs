using System;
using System.Collections.Generic;
using System.Text;
using SailClubClassLibrary.Models;
namespace SailClubConsoleMenu
{
    public static class ConsoleApplication
    {
        
        public static void RunConsoleApplication()
        {
            //member menu
            List<ConsoleMenuItem> memberMenuItems = new List<ConsoleMenuItem>();
            memberMenuItems.Add(new ConsoleMenuItem("1", new MenuInstanceCreation("Opret Medlem", typeof(Member)), "Opret Medlem"));
            Menu memberMenu = new Menu(memberMenuItems, "Medlemmer");

            //boat menu
            List<ConsoleMenuItem> boatMenuItems = new List<ConsoleMenuItem>();
            Menu boatMenu = new Menu(boatMenuItems, "Både");

            //main menu
            List<ConsoleMenuItem> mainMenuItems = new List<ConsoleMenuItem>();
            mainMenuItems.Add(new ConsoleMenuItem("1", memberMenu, "Medlemmer"));
            mainMenuItems.Add(new ConsoleMenuItem("2", boatMenu, "Både"));
            Menu mainMenu = new Menu(mainMenuItems, "Hovedmenu");

            mainMenu.RunMenu("");
        }
    }
}
