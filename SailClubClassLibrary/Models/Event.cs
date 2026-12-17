using System;
using System.Collections.Generic;
using System.Text;
using SailClubClassLibrary.Interfaces;

namespace SailClubClassLibrary.Models
{
    public class Event : IEvent
    {
        #region Instance Fields;
        private List<IMember> _participants = new List<IMember>();
        private DateTime _date;
        private DateTime _endDate;
        private string _description;
        private string _title;
        #endregion

        #region Properties

        public DateTime StartTime { get { return _date; } set { _date = value; } }
        public DateTime EndTime { get { return _endDate; } set { _endDate = value; } }
        public string Description { get { return _description; } set { _description = value; } }
        public string Title { get { return _title; } set { _title = value; } }

        #endregion

        #region Methods
        public Event(DateTime date, DateTime endDate, string description, string title)
            {
                _date = date;
                _endDate = endDate;
                _description = description;
                _title = title;
            }

        public void DeleteSignup(IMember member)
        {
            _participants.Remove(member);
        }

        public List<IMember> GetAllParticipants()
        {
            return _participants;
        }

        public void SignUpMember(IMember member)
        {
            if (!_participants.Contains(member))
            {
                _participants.Add(member);
            }
            
        }

        public override string ToString()
        {
            return $"Begivenhed: {Title}: {Description}. Start: {StartTime} Slut: {EndTime} Antal deltagere: {_participants.Count}";
        }
        #endregion
    }
}