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
        public void CreateBooking(DateTime timeAndDay, IBoat boat)
        {
            Booking b = new Booking(timeAndDay, "", null, (Boat)boat);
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

        public override string ToString()
        {
            string text = "";
            foreach (IBooking b in _bookings)
            {
                text += b.ToString() + "\n";
            }
            return text;
        }
        #endregion
    }
}