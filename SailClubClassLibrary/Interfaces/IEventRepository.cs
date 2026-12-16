using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Interfaces
{
    public interface IEventRepository
    {
        #region Methods
        public void AddEvent(IEvent ievent);
        public void SignUpForEvent(IMember member, IEvent ievent);
        public void DeleteEvent(IEvent ievent);

        public List<IEvent> GetAllEvents();
        #endregion
    }
}
