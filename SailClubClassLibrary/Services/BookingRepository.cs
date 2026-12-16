using SailClubClassLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using SailClubClassLibrary.Models;
using SailClubClassLibrary.Helpers;
namespace SailClubClassLibrary.Services
{
    public class BookingRepository : IBookingRepository
    {
        #region Instance Fields
        private List<IBooking> _bookings = new List<IBooking>();
        #endregion
        #region Methods
        public void CreateBooking(DateTime startTime, DateTime endTime, IBoat boat, string destination, IMember bookingMember)
        {
            Booking b = new Booking(startTime, endTime, destination, bookingMember, boat);
            foreach (IBooking booking in _bookings)
            {
                if (booking.BookedBoat == boat)
                {
                    if(DateTimeHelper.DateTimeIntervalsOverlap(startTime, endTime, booking.StartTime, booking.EndTime))
                    {
                        //already occupied
                        return;
                    }
                }

            }

            _bookings.Add(b);
        }
        public void DeleteBooking(IBooking booking)
        {
            _bookings.Remove(booking);
        }
        public void ChangeBooking(IBooking oldBooking, DateTime newStartTime, DateTime newEndTime, string newDestination, IBoat newBoat, IMember newBookingMember)
        {
            Booking b = new Booking(newStartTime, newEndTime, newDestination, newBookingMember, newBoat);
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