using SailClubClassLibrary.Models;
using System.Xml.Linq;

public class MotorBoat : Boat {

    private string _motorDescription;

    public MotorBoat(string name, string boatModel, int height, int width, int depth, string motorDescription) : base(name, boatModel, height, width, depth)
    { 
    _motorDescription = motorDescription;
    }

    #region Methods
    public override string ToString()
    {
        return $"Motorbåd: {_name}, Model: {_boatModel}, Dimensioner H x B x D: {_height} x {_width} x {_depth}cm, Motortype {_motorDescription}";
    }
    #endregion
}