public abstract class BuildingElement
{
    public string Name { get; set; } = string.Empty;
    public string Material { get; set; } = string.Empty;   

    public BuildingElement(string name, string material)
    {
        Name = name;
        Material = material;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Element: {Name}, Material: {Material}");
    }

    public abstract double CalculateVolume();
}

