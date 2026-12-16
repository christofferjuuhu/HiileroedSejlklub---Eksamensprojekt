using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;
using SailClubClassLibrary.Models;
using SailClubClassLibrary.Services;
namespace SailClubConsoleMenu
{
    public static class ConsoleApplication
    {
        
        public static void RunConsoleApplication()
        {
            MemberRepository mr = new MemberRepository();
            BoatRepository br = new BoatRepository();
            //boat repo
            //events
            //..

            /////////////////////////////////////////////////////////////////////////
            //member menu
            List<ConsoleMenuItem> memberMenuItems = new List<ConsoleMenuItem>();
            memberMenuItems.Add(new ConsoleMenuItem("1", new MenuInstanceCreation("Opret medlem", typeof(Member),mr.AddMember), "Opret Medlem"));
            memberMenuItems.Add(new ConsoleMenuItem("2", new MenuFunctionCall(() => Console.WriteLine(MemberRepository.instance)), "Display Medlemmer"));
            Menu memberMenu = new Menu(memberMenuItems, "Medlemmer");

            //boat menu
            List<ConsoleMenuItem> boatMenuItems = new List<ConsoleMenuItem>();
            var boatCreationMenu = new MenuInstanceCreation("Opret båd", typeof(Boat), br.AddBoat);
            var boatConsoleMenuItem = new ConsoleMenuItem("1", boatCreationMenu, "Opret båd");
            boatMenuItems.Add(boatConsoleMenuItem);
            boatMenuItems.Add(new ConsoleMenuItem("2", new MenuFunctionCall(() => Console.WriteLine(br)), "Display både"));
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
