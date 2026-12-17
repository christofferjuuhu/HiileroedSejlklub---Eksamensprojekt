using SailClubConsoleMenu.Helpers;
using SailClubClassLibrary.Models;
using SailClubClassLibrary.Services;
using SailClubConsoleMenu.MenuModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;
namespace SailClubConsoleMenu
{
    public static class ConsoleApplication
    {
        public static Member currentUser = null;
        public static void RunConsoleApplication()
        {
            //repositories
            MemberRepository memberRepo = new MemberRepository();
            memberRepo.AddMember(new Member("Poul", "123123123", "Poul@Poul.dk", true));

            BoatRepository boatRepo = new BoatRepository();
            BookingRepository bookingRepo = new BookingRepository();

            /////////////////////////////////////////////////////////////////////////
            //member menu
            

            //boat menu
            MenuInstanceCreation boatCreationMenu = new MenuInstanceCreation(typeof(Boat), boatRepo.AddBoat, "Opret båd");
            MenuInstanceDeletion boatDeletionMenu = new MenuInstanceDeletion(typeof(Boat), boatRepo.DeleteBoat, boatRepo.GetAllBoats, "Slet båd");
            Dictionary<string, MenuBase> boatMenuInputMapping = new Dictionary<string, MenuBase> {
                {"1",boatCreationMenu},
                {"2",boatDeletionMenu}
                };
            MenuSubmenus boatMenu = new MenuSubmenus(boatMenuInputMapping, "Både");



            //main menu (admin)
            Dictionary<string, MenuBase> adminMenuInputMapping = new Dictionary<string, MenuBase> {
                {"1",boatMenu }
                };

            MenuSubmenus adminMenu = new MenuSubmenus(adminMenuInputMapping, "Hoved Menu (Admin)");



            Dictionary<string, MenuBase> mainMenuInputMapping = new Dictionary<string, MenuBase> {
                {"1",adminMenu }
                };

            MenuSubmenus mainMenu = new MenuSubmenus(mainMenuInputMapping, "Vælg Menu");

            currentUser = (Member)ConsoleApplicationHelpers.ChooseMember(memberRepo);
            if (currentUser == null)
            {
                throw new Exception("error, Chosen member is null");
            }
            mainMenu.RunMenu("");
        }
    }
}
