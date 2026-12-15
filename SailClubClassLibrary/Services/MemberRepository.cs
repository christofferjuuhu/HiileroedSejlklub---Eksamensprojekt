using SailClubClassLibrary.Exceptions;
using SailClubClassLibrary.Interfaces;
using SailClubClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Services
{
    public class MemberRepository : IMemberRepository
    {
        public static MemberRepository? instance = null;

        #region Instance Fields
        private List<IMember> _members = new List<IMember>();
        #endregion

        #region Properties
        public int Count { get { return _members.Count; } }
        #endregion

        #region Methods
        public MemberRepository()
        {
            if (instance == null) { instance = this; }
        }

        public void AddMember(IMember member)
        {
            foreach (IMember m in _members)
            {
                if (m.Name == member.Name &&
                    m.EmailAddress == member.EmailAddress &&
                    m.PhoneNumber == member.PhoneNumber
                    )
                {
                    throw new DuplicateMemberException("Member attempted to be added is a duplicate");
                }
            }
            _members.Add(member);
        }

        public void RemoveMember(IMember member)
        {
            _members.Remove(member);
        }


        public override string ToString()
        {
            string text = "";
            foreach (IMember m in _members)
            {
                text += m.ToString() + "\n";
            }
            return text;
        }

        #endregion
    }
}
