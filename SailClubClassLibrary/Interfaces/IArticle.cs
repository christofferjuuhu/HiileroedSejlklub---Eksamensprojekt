using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Interfaces
{
    public interface IArticle
    {
        
        #region constructor
        public void Article(string author, string title, string text, DateTime creationdate);
        #endregion
    }
}
