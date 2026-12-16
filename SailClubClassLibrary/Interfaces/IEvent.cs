using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Interfaces
{
    public interface IEvent
    {

        #region Properties
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Description { get; set; }
        public string Title { get; set; }
        #endregion

        #region Methods
        public List<IMember> GetAllParticipants();
        public void SignUpMember(IMember member);
        public void DeleteSignup(IMember member);
        #endregion

    }
}
