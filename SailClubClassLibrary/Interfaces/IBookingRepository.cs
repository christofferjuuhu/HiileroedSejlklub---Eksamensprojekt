using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Interfaces
{
    public interface IBookingRepository
    {
        #region Methods
        public void CreateBooking(DateTime startTime, DateTime endTime, IBoat boat, string destination,IMember bookingMember);
        public void DeleteBooking(IBooking booking);
        public void ChangeBooking(IBooking oldBooking, DateTime newStartTime, DateTime newEndTime, string newDestination, IBoat newBoat, IMember newBookingMember);
        #endregion
    }
}
