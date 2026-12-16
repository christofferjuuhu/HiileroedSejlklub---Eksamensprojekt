using SailClubClassLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using SailClubClassLibrary.Models;
namespace SailClubClassLibrary.Services
{
    public class BookingRepository : IBookingRepository
    {
        #region Instance Fields
        private List<IBooking> _bookings = new List<IBooking>();
        #endregion
        #region Methods
        public void CreateBooking(DateTime timeAndDay, IBoat boat, string destination, IMember bookingMember)
        {
            Booking b = new Booking(timeAndDay, destination, bookingMember, boat);
            foreach (IBooking booking in _bookings)
            {
                if (booking.BookedBoat == boat)
                {
                    if(false)
                    { 
                    
                    }
                }

            }

            _bookings.Add(b);
        }
        public void DeleteBooking(IBooking booking)
        {
            _bookings.Remove(booking);
        }
        public void ChangeBooking(IBooking oldBooking, DateTime newTimeAndDay, IBoat newBoat)
        {
            Booking b = new Booking(newTimeAndDay, "", null, (Boat)newBoat);
            _bookings.Remove(oldBooking);
            _bookings.Add(b);
        }

        public void CreateBooking(DateTime timeAndDay, IBoat boat)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}