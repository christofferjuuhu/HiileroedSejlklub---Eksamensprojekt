using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Interfaces
{
    public interface IMemberRepository
    {
        #region Methods
        public void AddMember(IMember member);
        public void RemoveMember(IMember member);
        public void DeleteMember(IMember member);
        #endregion
    }
}
