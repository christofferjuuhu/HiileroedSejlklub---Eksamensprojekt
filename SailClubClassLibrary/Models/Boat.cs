using SailClubClassLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Models
{
    public class Boat : IBoat
    {
        #region Instance fields
        protected string _name;
        protected string _boatModel;
        protected int _height;
        protected int _width;
        protected int _depth;
        protected List<BoatLogItem> _boatLog;
        #endregion

        #region Constructor
        public Boat(string name, string boatModel, int height, int width,int depth)
        {
            _name = name;
            _boatModel = boatModel;
            _height = height;
            _width  = width;
            _depth = depth;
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
