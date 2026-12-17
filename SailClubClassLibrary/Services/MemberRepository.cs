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
        private Dictionary<int,IMember> _members = new Dictionary<int, IMember>();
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
            if (!_members.ContainsKey(member.Id))
            {
                _members.Add(member.Id, member);
            }
            else
            {
                throw new DuplicateMemberException("Member attempted to be added is a duplicate");
            }

        }

        public void RemoveMember(IMember member)
        {
            _members.Remove(member.Id);
        }

        public List<IMember> GetAllMembers()
        {
            return _members.Values.ToList();
        }

        public override string ToString()
        {
            string text = "";
            foreach (IMember m in _members.Values)
            {
                text += m.ToString() + "\n";
            }
            return text;
        }

        #endregion
    }
}
