public class Beam : BuildingElement, IweightCalculator
{
    public double Length { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }

    public Beam(
        string name,
        string material,
        double length,
        double width,
        double height)
        : base(name, material)
    {
       Length = length;
       Width = width;
       Height = height;
    }

    public override double CalculateVolume()
    {
        return Length * Width * Height;
    }

    public override void DisplayInfo()
    {
       Console.WriteLine($"Element: {Name}, Material: {Material}, {Name} Volume: {CalculateVolume()}, {Name} Weigth: {CalculateWeight()}");
    }

    public double CalculateWeight()
    {
        return CalculateVolume() * 2400;
    }
}
