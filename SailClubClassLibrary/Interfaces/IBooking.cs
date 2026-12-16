using SailClubClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Interfaces
{
    public interface IBooking
    {

        #region Properties
        public IBoat BookedBoat { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public IMember BookingMember { get; set; }
        #endregion
    }
}
