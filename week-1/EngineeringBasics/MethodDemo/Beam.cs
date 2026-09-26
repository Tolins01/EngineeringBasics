public class Beam
{

    private string _name = string.Empty;
    private double _height; // in millimeters

    private double _width; // in millimeters

    private double _length; // in meters

    public string Name
    {
        get
        {
            return _name;
        }
        set
        {
            _name = value;
        }
    }

    public double Height
    {
        get
        {
            return _height;
        }
        set
        {
            if (value > 0)
            {
                _height = value;
            }
            else
            {
                Console.WriteLine("Height must be greater than zero.");
            }
        }
    } // in millimeters
    public double Width
    {
        get
        {
            return _width;
        }
        set
        {
            if (value > 0)
            {
                _width = value;
            }
            else
            {
                Console.WriteLine("Width must be greater than zero.");
            }
        }
    } // in millimeters
    public double Length
    {
        get
        {
            return _length;
        }
        set
        {
            if (value > 0)
            {
                _length = value;
            }
            else
            {
                Console.WriteLine("Length must be greater than zero.");
            }
        }
    } // in meters
}