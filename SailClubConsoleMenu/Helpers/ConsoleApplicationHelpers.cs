using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace EksamensProjekt.SailClubConsoleMenu.Helpers
{
    public static class ConsoleApplicationHelpers
    {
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
    }
}
