using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Interfaces
{
    public interface IBoatRepository
    {
        #region Methods
        public void AddBoat(IBoat boat);
        public void UpdateBoat(IBoat oldBoat, IBoat newBoat);
        public void DeleteBoat(IBoat boat);
        #endregion
    }
}
