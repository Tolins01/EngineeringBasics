namespace MethodOverloadingDemo;

using InheritanceDemo;

class Program
{
    private static void Main()
    {
        // Create an instance of the Calculator class
        OverloadingEngineeringCalculator calculator = new OverloadingEngineeringCalculator();

        EngineeringCalculation engineeringCalculator = new EngineeringCalculation();

        // Create instances of Beam and Column
        Beam beam = new Beam();
        beam.Name = "B1";
        beam.Height = 300;
        beam.Width = 500;
        beam.Length = 6;

        Column column = new Column();
        column.Name = "C1";
        column.Height = 4000;
        column.Width = 400;
        column.Length = 4;

        // Calculate the volume of the Beam and Column using method overloading
        double beamVolume = calculator.CalculateVolume(beam);
        double columnVolume = calculator.CalculateVolume(column);

        // Calculate the volume of a rectangular prism using method overloading
        double prismVolume = calculator.CalculateVolume(200, 6000, 12);

        // Display the results
        engineeringCalculator.DisplayStructuralElementProperties(beam);

        engineeringCalculator.DisplayStructuralElementProperties(column);

        Console.WriteLine($"Volume of Rectangular Prism: {prismVolume} m³");

    }
}
