public class Column
{
    public string Name { get; set; } = string.Empty;
    public double Length { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }

    public Column(string name, double length, double width, double height)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty.");

        if (height <= 0)
            throw new ArgumentException("Height must be greater than zero.");

        if (length <= 0)
            throw new ArgumentException("Length must be greater than zero.");

        if (width <= 0)
            throw new ArgumentException("Width must be greater than zero.");

        Name = name;
        Length = length;
        Width = width;
        Height = height;
    }

    public double CalculateVolume()
    {
        return Length * Width * Height;
    }
}