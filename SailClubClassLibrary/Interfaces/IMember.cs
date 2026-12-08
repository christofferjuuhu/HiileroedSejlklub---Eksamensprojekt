using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Interfaces
{
    public interface IMember
    {
        #region Properties
        public string Name { get; }
        public string PhoneNumber { get; }
        public string EmailAddress { get; }
        public int Id { get; }
        public bool IsAdmin { get; }
        #endregion
    }
}
