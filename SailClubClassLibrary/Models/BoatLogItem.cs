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
        #region Constructor
        public BoatLogItem(DateTime timeAndDay, string description, IMember memberAuthor)
        {
            _timeAndDay = timeAndDay;
            _description = description;
            _memberAuthor = memberAuthor;
        }
        #endregion
        #region Methods
        public override string ToString()
        {
            return $"Dato: {_timeAndDay.Day}/{_timeAndDay.Month}/{_timeAndDay.Year} {_timeAndDay.Hour}:{_timeAndDay.Minute}, Beskrivelse: {_description}, Forfatter: {_memberAuthor}";
        }
        #endregion
    }
}
