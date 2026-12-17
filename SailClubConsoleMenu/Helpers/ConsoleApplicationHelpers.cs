using SailClubClassLibrary.Interfaces;
using SailClubClassLibrary.Services;
using SailClubClassLibrary.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace SailClubConsoleMenu.Helpers
{
    public static class ConsoleApplicationHelpers
    {

        private static readonly int OBJECTS_PER_PAGE = 10;
        private static readonly Dictionary<string, string> textNames = new Dictionary<string, string> {
            //generic
            {"name","Navn" },
            //boats
            {"boatModel","Båd model" },
            {"height","Højde" },
            {"width","Bredde" },
            {"sailNumber","Sejlnummer" },
            //member
            {"emailAdress","Email adresse" }
        };
        
        public static string ParsePropertyNameIntoReadAble(string propertyName)
        {
            if (textNames.ContainsKey(propertyName))
            { 
            return textNames[propertyName];
            }

            if (textNames.ContainsKey(propertyName.ToLower()))
            {
                return textNames[propertyName.ToLower()];
            }

            //fallback method if it does not exist in the predefined names:
            string text = Regex.Replace(propertyName, @"[^\p{L}\p{N}]+|(?<=[\p{Ll}\p{N}])(?=\p{Lu})|(?<=\p{Lu})(?=\p{Lu}\p{Ll})", " ").Trim();
            text = text.ToLower();
            return char.ToUpper(text[0]) + text[1..];
            
            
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

        public static IMember? ChooseMember(MemberRepository memberRepo)
        {

            int objectCount = memberRepo.Count;
            List<IMember> allMembers = memberRepo.GetAllMembers();
            int page = 0;

            bool quit = false;
            while (!quit)
            {
                Console.Clear();
               

                Console.WriteLine($"Side {page + 1} af {(objectCount / OBJECTS_PER_PAGE) + 1}, næste side: e, forrige side: w");
                Console.WriteLine("---------------------------------------------");
                for (int i = 0; i < OBJECTS_PER_PAGE - 1; i++)
                {
                    if (i + OBJECTS_PER_PAGE * page < objectCount)
                    {
                        IMember mem = allMembers[i + OBJECTS_PER_PAGE * page];
                        if (mem == null) { throw new Exception("Unexpected null value in repository"); }
                        Console.WriteLine((i + 1).ToString() + ". " + mem.ToString());
                    }
                }


                string? userInput = ReadUserInput();

                for (int i = 0; i < OBJECTS_PER_PAGE - 1; i++)
                {
                    if (i + OBJECTS_PER_PAGE * page < objectCount)
                    {
                        if (userInput == (i + 1).ToString())
                        {
                            return allMembers[i + OBJECTS_PER_PAGE * page];
                        }
                    }
                }


                if (userInput == "w")
                {
                    page -= 1;
                    if (page < 0)
                    {
                        page = 0;
                    }
                }

                if (userInput == "e")
                {
                    page += 1;
                    if (page * OBJECTS_PER_PAGE > objectCount)
                    {
                        page -= 1;
                    }
                }

            }
            return null;
        }
    }
}
