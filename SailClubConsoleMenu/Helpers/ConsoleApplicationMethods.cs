using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubConsoleMenu.Helpers
{
    public static class ConsoleApplicationMethods
    {
        //parse user-written input and return true/false if it worked. 
        public static bool ParseUserInputAsType<T>(string? userInput, out T? result) where T : IParsable<T>
        {
            return T.TryParse(userInput, null, out result);
        }
    }
}
