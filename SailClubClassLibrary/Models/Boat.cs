using SailClubClassLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Models
{
    public class Boat : IBoat
    {
        #region Instance fields
        private string _name;
        private string _boatModel;
        private int _sailNumber;
        private int _height;
        private int _width;
        private int _depth;
        private string _motorDescription;
        private List<BoatLogItem> _boatLog;
        #endregion

        #region Mehods
        public Boat(string name, string boatModel,int sailNumber, int height, int width,int depth ,string motorDescription)
        {
            _name = name;
            _boatModel = boatModel;
            _sailNumber = sailNumber;
            _height = height;
            _width  = width;
            _depth = depth;
            _motorDescription = motorDescription;
            _boatLog = new List<BoatLogItem>();
        }


        public override string ToString()
        {
            return $"Båd: {_name}, Model: {_boatModel} plus mere hehe";
        }
        #endregion
    }
}
