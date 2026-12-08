using SailClubClassLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Services
{
    public class MemberRepository : IMemberRepository
    {
        #region Instance Fields
        private List<IMember> _members = new List<IMember>();
        #endregion
        public void AddMember(IMember member)
        {
            _members.Add(member);
        }

        public void RemoveMember(IMember member)
        {
            _members.Remove(member);
        }
    }
}
