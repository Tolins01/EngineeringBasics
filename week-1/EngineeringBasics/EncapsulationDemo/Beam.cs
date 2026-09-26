public class Beam
{
    private double _height;
    private double _width;
    private double _length;
    private Int32 _concreteGrade;

    private string _name = string.Empty;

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
    }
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
    }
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
    }

    public Int32 ConcreteGrade
    {
        get
        {
            return _concreteGrade;
        }
        set
        {
            if (value > 10)
            {
                _concreteGrade = value;
            }
            else
            {
                Console.WriteLine("Value must be greater than 10.");
            }
        }
    }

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
}

