
public class StructuralElement
{
    private string _name = string.Empty;
    private string _material = string.Empty;
    private double _height;
    private double _width;
    private double _length;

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

    public string Material
    {
        get
        {
            return _material;
        }
        set
        {
            _material = value;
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