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
        public Article(string author, string title, string text, DateTime creationdate)
        {
            _author = author;
            _title = title;
            _text = text;
            _creationDate = creationdate;
        }
        #endregion
        #region Methods
        public override string ToString()
        {
            return $"Article: {_title} by {_author}, created on {_creationDate.Day}/{_creationDate.Month}/{_creationDate.Year}. Text: {_text}";
        }
        #endregion
    }
}