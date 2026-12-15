
using SailClubClassLibrary.Interfaces;

namespace SailClubClassLibrary.Models
{
    public class Member : IMember
    {
        #region Static fields
        static int memberIdsCounter = 0;
        #endregion

        #region Instance Fields
        private string _name;
        private string _phoneNumber;
        private string _emailAddress;
        private int _id;
        private bool _isAdmin;

        #endregion

        #region Properties
        public string Name { get { return _name; } }

        public string PhoneNumber { get { return _phoneNumber; } }

        public string EmailAddress { get { return _emailAddress; } }

        public int Id { get { return _id; } }

        public bool IsAdmin { get { return _isAdmin; } }

        #endregion


        #region Methods

        public Member(string name, string phoneNumber, string emailAddress, bool isAdmin)
        {
            _id = memberIdsCounter++;
            _name = name;
            _phoneNumber = phoneNumber;
            _emailAddress = emailAddress;
            _isAdmin = isAdmin;
        }


        public override string ToString()
        {
            if (IsAdmin)
            {
             return $"Medlem (Admin): {Name}, Telefon: {PhoneNumber}, Email: {EmailAddress}, Medlems-ID: {Id}";
            }
            return $"Medlem: {Name}, Telefon: {PhoneNumber}, Email: {EmailAddress}, Medlems-ID: {Id}";
        }

        #endregion
    }
}