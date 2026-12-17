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
            return $"Båd: {_name}, Model: {_boatModel}, Dimensioner H x B x D: {_height} x {_width} x {_depth}cm";
        }


        public void CreateBoatLogItem(string text, IMember creator)
        {
            BoatLogItem bli = new BoatLogItem(DateTime.Now, text, creator);
            _boatLog.Add(bli);
        }

        public void DeleteBoatLogItem(BoatLogItem item)
        {
            _boatLog.Remove(item);
        }

        public List<BoatLogItem> GetAllLogItems()
        {
            return _boatLog;
        }
        #endregion
    }
}
