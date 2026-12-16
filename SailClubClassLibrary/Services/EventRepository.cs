using SailClubClassLibrary.Interfaces;

namespace SailClubClassLibrary.Services
{


    public class EventRepository : IEventRepository
    {

        #region Instance Fields
        private List<IEvent> _events = new List<IEvent>();
        #endregion

        public void AddEvent(IEvent ievent)
        {
            _events.Add(ievent);
        }

        public void DeleteEvent(IEvent ievent)
        {
            _events.Remove(ievent);
        }

        public List<IEvent> GetAllEvents()
        {
            return _events;
        }

        public void SignUpForEvent(IMember member, IEvent ievent)
        {
            ievent.SignUpMember(member);
        }
    }

}