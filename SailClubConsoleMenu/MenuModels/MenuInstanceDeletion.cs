using System.Collections;

namespace SailClubConsoleMenu.MenuModels
{
    public class MenuInstanceDeletion : MenuBase
    {
        #region Constants

        private const int OBJECTS_PER_PAGE = 10;
        #endregion

        #region Instance Fields
        private Delegate _repositoryDeletionMethod;
        private Func<IList> _repositoryGetAllMethod;
        private Type _type;
        #endregion

        public MenuInstanceDeletion(Type type, Delegate repositoryDeletionMethod, Func<IList> repositoryGetAllMethod, string menuName) : base(menuName)
        {
            _repositoryDeletionMethod = repositoryDeletionMethod;
            _repositoryGetAllMethod = repositoryGetAllMethod;
            _type = type;
        }

        public override void PrintMenu(string header)
        {
            Console.WriteLine(header);

            Console.WriteLine("Indtast nummer for at slette båd. q for at anullere");
            Console.WriteLine("---------------------------------------------");
        }

        public override void RunMenu(string header)
        {
            string localheader = header + " > " + _menuName;

            Type listType = typeof(List<>).MakeGenericType(_type);
            IList objects = _repositoryGetAllMethod();
          
            if (objects == null)
            {
                throw new Exception($"Repository for type: {_type.Name} does not have underlying data container.");
            }
            
            int objectCount = objects.Count;
            int page = 0;

            bool quit = false;
            while (!quit)
            {
                Console.Clear();
                PrintMenu(localheader);
                
                Console.WriteLine($"Side {page+1} af {(objectCount/ OBJECTS_PER_PAGE)+1}, næste side: e, forrige side: w");
                Console.WriteLine("---------------------------------------------");
                for (int i =0; i < OBJECTS_PER_PAGE-1; i++)
                {
                    if (i+OBJECTS_PER_PAGE*page < objectCount)
                    {
                        object obj = objects[i + OBJECTS_PER_PAGE * page];
                        if (obj == null) { throw new Exception("Unexpected null value in repository"); }
                        Console.WriteLine((i+1).ToString() + ". qerqwerqwerwqerqwerqwe" + obj.ToString());
                    }
                }


                string? userInput = ReadUserInput();

                for (int i = 0; i < OBJECTS_PER_PAGE-1; i++)
                {
                    if (i + OBJECTS_PER_PAGE * page < objectCount)
                    {
                        if (userInput == (i+1).ToString())
                        {
                            object obj = objects[i+ OBJECTS_PER_PAGE * page];
                            _repositoryDeletionMethod.DynamicInvoke(obj);
                            quit = true;
                        }
                    }
                }


                if (userInput == "w")
                {
                    page-=1;
                    if (page < 0)
                    {
                        page = 0;
                    }
                }

                if (userInput == "e")
                {
                    page += 1;
                    if (page*OBJECTS_PER_PAGE > objectCount)
                    {
                        page -= 1;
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