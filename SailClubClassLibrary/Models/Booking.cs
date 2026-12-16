using SailClubClassLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Models
{
    public class Booking : IBooking
    {
        #region Instance Fields
        private DateTime _time;
        private string _destination;
        private IMember _bookingMember;
        private IBoat _boat;
        #endregion
        #region Constructor
        public Booking(DateTime time, string destination, IMember bookingMember,IBoat boat)
        {
            _time = time;
            _destination = destination;
            _bookingMember = bookingMember;
            _boat = boat;
        }

        public IBoat BookedBoat { get { return _boat; } set { _boat = value; } }
        #endregion
    }
}