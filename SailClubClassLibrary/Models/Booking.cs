using SailClubClassLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Models
{
    public class Booking : IBooking
    {
        #region Instance Fields
        private DateTime _startTime;
        private DateTime _endTime;
        private string _destination;
        private IMember _bookingMember;
        private IBoat _boat;
        #endregion

        #region Properties
        public IBoat BookedBoat { get { return _boat; } set { _boat = value; } }
        public DateTime StartTime { get { return _startTime; } set { _startTime = value; } }
        public DateTime EndTime { get { return _endTime; } set { _endTime = value; } }
        public IMember BookingMember { get { return _bookingMember; } set { _bookingMember = value; } }
        #endregion

        #region Constructor
        public Booking(DateTime startTime, DateTime endTime, string destination, IMember bookingMember,IBoat boat)
        {
            _startTime = startTime;
            _endTime = endTime;
            _destination = destination;
            _bookingMember = bookingMember;
            _boat = boat;
        }

        
        #endregion
    }
}