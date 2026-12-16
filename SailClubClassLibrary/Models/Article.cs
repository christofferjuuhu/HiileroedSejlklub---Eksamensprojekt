using System;
using System.Collections.Generic;
using System.Text;
using SailClubClassLibrary.Interfaces;

namespace SailClubClassLibrary.Models
{
    public class Article : IArticle
    {
        #region Instance Fields
        private string _author;
        private string _title;
        private string _text;
        private DateTime _creationDate;
        #endregion

        #region constructor
        public void CreateArticle(string author, string title, string text, DateTime creationdate)
        {
            _author = author;
            _title = title;
            _text = text;
            _creationDate = creationdate;
        }
        #endregion
    }
}