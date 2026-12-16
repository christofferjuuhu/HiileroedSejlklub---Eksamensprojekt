using SailClubClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Interfaces
{
    public interface IBooking
    {

        public IBoat BookedBoat { get; set; }
    }
}
