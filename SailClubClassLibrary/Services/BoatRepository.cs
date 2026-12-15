
using SailClubClassLibrary.Interfaces;

namespace SailClubClassLibrary.Services
{


    public class BoatRepository : IBoatRepository
    {
        #region Instance Fields
        private List<IBoat> _boats = new List<IBoat>();
        #endregion

        #region Methods
        public void AddBoat(IBoat boat)
        {
            _boats.Add(boat);
        }

        public void DeleteBoat(IBoat boat)
        {
            _boats.Remove(boat);
        }

        public void UpdateBoat(IBoat oldBoat, IBoat newBoat)
        {
            DeleteBoat(oldBoat);
            AddBoat(newBoat);
        }

        public List<IBoat> GetAllBoats()
        {
            return _boats;
        }

        public override string ToString()
        {
            string text = "";
            foreach (IBoat boat in _boats)
            { 
            text += boat.ToString() + "\n";
            }
            return text;
        }
        #endregion



    }

}