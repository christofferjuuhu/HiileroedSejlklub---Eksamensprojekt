using SailClubClassLibrary.Models;

public class SailBoat : Boat
{


    private string _sailNumber;

    public string SailNumber { get { return _sailNumber; } }

    #region Methods
    public SailBoat(string name,string boatModel,string sailNumber,int height, int width,int depth):base(name,boatModel,height,width,depth)
    { 
    _sailNumber = sailNumber;
    }

    
    public override string ToString()
    {
        return $"Sejlbåd: {_name}, Model: {_boatModel}, Dimensioner H x B x D: {_height} x {_width} x {_depth}cm, sejlnummer {_sailNumber}";
    }

    #endregion
}