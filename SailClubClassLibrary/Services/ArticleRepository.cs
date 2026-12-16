using SailClubClassLibrary.Interfaces;
using SailClubClassLibrary.Models;
namespace SailClubClassLibrary.Services
{
    public class ArticleRepository : IArticleRepository
    {
        #region Instance Fields
        private List<IArticle> _articles = new List<IArticle>();
        #endregion

        #region Methods
        public void AddArticle(IArticle article)
        {
            _articles.Add(article);
        }
        public void RemoveArticle(IArticle article)
        {
            _articles.Remove(article);
        }
        public void UpdateArticle(IArticle oldArticle, IArticle newArticle)
        {
            RemoveArticle(oldArticle);
            AddArticle(newArticle);
        }
        #endregion
    }
}