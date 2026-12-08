using System;
using System.Collections.Generic;
using System.Text;
using SailClubClassLibrary.Interfaces;

namespace SailClubClassLibrary.Models
{
    public class Event : IEvent
    {
            #region Instance Fields;
            DateTime _time;
            DateTime _endDate;
            string _description = "";
            #endregion

            public Event(DateTime time, DateTime endDate, string description)
            {
                _time = time;
                _endDate = endDate;
                _description = description;
            }
    }
}