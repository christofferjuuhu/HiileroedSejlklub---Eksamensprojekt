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
        private string _sailNumber;
        private int _height;
        private int _width;
        private int _depth;
        private string _motorDescription;
        private List<BoatLogItem> _boatLog;
        #endregion

        #region Constructor
        public Boat(string name, string boatModel,string sailNumber, int height, int width,int depth ,string motorDescription)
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
        #endregion
        #region Methods
        public override string ToString()
        {
            return $"Båd: {_name}, Model: {_boatModel}, Sejlnummer: {_sailNumber}, Dimensioner H x B x D: {_height} x {_width} x {_depth}cm, Motortype {_motorDescription}";
        }
        #endregion
    }
}
