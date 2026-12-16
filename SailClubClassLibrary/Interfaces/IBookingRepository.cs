using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Interfaces
{
    public interface IBookingRepository
    {
        #region Methods
        public void CreateBooking(DateTime timeAndDay, IBoat boat, string destination,IMember bookingMember);
        public void DeleteBooking(IBooking booking);
        public void ChangeBooking(IBooking oldBooking, DateTime newTimeAndDay, IBoat newBoat);
        #endregion
    }
}
