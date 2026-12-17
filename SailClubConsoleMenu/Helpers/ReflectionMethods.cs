using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace SailClubConsoleMenu.Helpers
{
    public static class ReflectionMethods
    {
        //Get a constructor of a class. We do not want different systems to interact with different constructors
        //This method is a "one source of truth" for which specific constructor to use, for which we have chosen the one with most parameters.
        public static ConstructorInfo GetConstructorOfClass(Type type)
        {
            return type.GetConstructors().OrderByDescending(c => c.GetParameters().Length).First();
        }

       
    }
}
