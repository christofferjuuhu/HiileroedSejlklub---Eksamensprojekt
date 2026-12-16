using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Interfaces
{
    public interface IArticleRepository
    {
        #region Methods
        public void AddArticle(IArticle article);
        public void RemoveArticle(IArticle article);
        public void UpdateArticle(IArticle oldArticle, IArticle newArticle);
        #endregion
    }
}
