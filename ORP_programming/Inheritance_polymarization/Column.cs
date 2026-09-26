class Column : BuildingElement
{
    public double Height { get; set; }
    public double Width { get; set; }
    public double Depth { get; set; }

    public Column(string name, string material, double height, double width, double depth) : base(name, material)
    {
        Height = height;
        Width = width;
        Depth = depth;
    }

     public override void DisplayInfo()
    {
       Console.WriteLine($"Element: {Name}, Material: {Material}, {Name} Volume: {CalculateVolume()}, {Name} Weigth: {CalculateWeight()}");
    }
    public override double CalculateVolume()
    {
        return Height * Width * Depth ;
    }
      public double CalculateWeight()
    {
        return CalculateVolume() * 2400;
    }
}