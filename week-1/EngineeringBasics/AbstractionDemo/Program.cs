public class Program
{
    public static void Main(string[] args)
    {
        Beam beam = new Beam();

        beam.Name = "B1";
        beam.Height = 450;
        beam.Width = 230;
        beam.Length = 6;
        beam.ConcreteGrade = 30;

        EngineeringCalculator calculator = new EngineeringCalculator();

        double volume = calculator.CalculateVolume(beam);
        double weight = calculator.CalculateWeight(beam);

        Console.WriteLine("===== Beam Report =====");
        Console.WriteLine($"Beam Name: {beam.Name}");
        Console.WriteLine($"Height: {beam.Height} mm");
        Console.WriteLine($"Width: {beam.Width} mm");
        Console.WriteLine($"Length: {beam.Length} m");
        Console.WriteLine($"Concrete Grade: C{beam.ConcreteGrade}");
        Console.WriteLine($"Volume: {volume:F3} m³");
        Console.WriteLine($"Weight: {weight:F2} kg");
    }
}