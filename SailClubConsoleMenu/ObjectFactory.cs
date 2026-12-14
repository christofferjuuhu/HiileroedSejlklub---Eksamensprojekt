using System;
using System.Collections.Generic;
using System.Text;
using SailClubConsoleMenu.Helpers;
namespace SailClubConsoleMenu
{
    public static class ObjectFactory
    {

        public static void CreateInstance(Type type, Delegate repositoryAddMethod, object?[] instanceData)
        {

            //Find and get the constructor of the class
            var constructor = ReflectionMethods.GetConstructorOfClass(type);

            //create an instance of the class
            var instance = constructor.Invoke(instanceData);

            //put our instance into the repository
            repositoryAddMethod.DynamicInvoke(instance);
        }
    }
}
