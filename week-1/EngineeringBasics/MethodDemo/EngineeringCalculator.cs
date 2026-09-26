
public class EngineeringCalculator
{
    public double CalculateVolume(Beam beam)
    {
        return Math.Round(beam.Height / 1000 * (beam.Width / 1000) * beam.Length, 2);
    }

    public double CalculateWeight(Beam beam)
    {
        const double density = 2400; // kg/m³ for concrete
        return CalculateVolume(beam) * density;
    }

    public double CalculateSurfaceArea(Beam beam)
    {
        return Math.Round(2 * (beam.Height / 1000 * (beam.Width / 1000) + beam.Height / 1000 * beam.Length + (beam.Width / 1000) * beam.Length), 2);
    }

    public double CalculateConcreteCost(Beam beam, double costPerCubicMeter)
    {
        double volume = CalculateVolume(beam);
        return volume * costPerCubicMeter;
    }

    public bool IsValidBeam(Beam beam)
    {
        // return true if
        // Height > 0
        // Width > 0
        // Length > 0
        return beam.Height > 0 && beam.Width > 0 && beam.Length > 0;
    }
    public void DisplayBeamProperties(Beam beam)
    {
        Console.WriteLine("=========================");
        Console.WriteLine("    BEAM REPORT");
        Console.WriteLine("=========================");
        Console.WriteLine();
        Console.WriteLine($"Name            : {beam.Name}");
        Console.WriteLine($"Height          : {beam.Height} mm");
        Console.WriteLine($"Width           : {beam.Width} mm");
        Console.WriteLine($"Length          : {beam.Length} m");
        Console.WriteLine();
        Console.WriteLine($"Volume          : {CalculateVolume(beam)} m³");
        Console.WriteLine($"Weight          : {CalculateWeight(beam)} kg");
        Console.WriteLine($"Surface Area    : {CalculateSurfaceArea(beam)} m²");
        Console.WriteLine($"Concrete Cost   : ${CalculateConcreteCost(beam, 100):F2}");
        Console.WriteLine();
        Console.WriteLine("=========================");
    }
}
