internal class Program
{
    static void Main(string[] args)
    {
        Beam beam = new Beam();
        beam.Name = "Beam A";
        beam.Height = 300; // in millimeters
        beam.Width = 500; // in millimeters
        beam.Length = 6; // in meters

        EngineeringCalculator calculator = new EngineeringCalculator();
        if (calculator.IsValidBeam(beam))
        {
            calculator.DisplayBeamProperties(beam);
        }
        else
        {
            Console.WriteLine("Beam data is invalid.");
        }
        calculator.DisplayBeamProperties(beam); // Display beam properties
    }
}
