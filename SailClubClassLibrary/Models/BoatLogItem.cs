using SailClubClassLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Models
{
    public class BoatLogItem
    {
        #region Instance Fields
        private DateTime _timeAndDay;
        private string _description;
        private IMember _memberAuthor;
        #endregion
    }
}
