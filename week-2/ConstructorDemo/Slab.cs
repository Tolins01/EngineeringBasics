public class Slab
{
    public string Name { get; set; } = string.Empty;
    public double Length { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }

    // Constructor
    public Slab(string name, double length, double width, double height)
    {

        if (height <= 0)
        {
            throw new ArgumentException("Height must be greater than zero.");
        }

        if (length <= 0)
        {
            throw new ArgumentException("Length must be greater than zero.");
        }

        if (width <= 0)
        {
            throw new ArgumentException("Width must be greater than zero.");
        }

        Name = name;
        Length = length;
        Width = width;
        Height = height;



    }

    // Method to calculate volume
    public double CalculateVolume()
    {
        return Length * Width * Height;
    }
}