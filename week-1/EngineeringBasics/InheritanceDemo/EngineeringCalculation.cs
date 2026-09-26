namespace InheritanceDemo;
public class EngineeringCalculation
{
    private const double ConcreteDensity = 2400; // kg/m³

    public double CalculateVolume(StructuralElement element)
    {
        return Math.Round(
            (element.Height / 1000) *
            (element.Width / 1000) *
            element.Length,
            2);
    }

    public double CalculateWeight(StructuralElement element)
    {
        return Math.Round(
            CalculateVolume(element) * ConcreteDensity,
            2);
    }

    public double CalculateSurfaceArea(StructuralElement element)
    {
        return Math.Round(
            2 * (
                (element.Height / 1000 * element.Width / 1000) +
                (element.Height / 1000 * element.Length) +
                (element.Width / 1000 * element.Length)
            ),
            2);
    }

    public double CalculateConcreteCost(
        StructuralElement element,
        double costPerCubicMeter)
    {
        return Math.Round(
            CalculateVolume(element) * costPerCubicMeter,
            2);
    }

    public bool IsValidStructuralElement(StructuralElement element)
    {
        return element.Height > 0 &&
               element.Width > 0 &&
               element.Length > 0;
    }

    public void DisplayStructuralElementProperties(
        StructuralElement element)
    {
        Console.WriteLine("=========================");
        Console.WriteLine($"    {element.GetType().Name.ToUpper()} REPORT");
        Console.WriteLine("=========================\n");

        Console.WriteLine($"Name         : {element.Name}");
        Console.WriteLine($"Height       : {element.Height} mm");
        Console.WriteLine($"Width        : {element.Width} mm");
        Console.WriteLine($"Length       : {element.Length} m");
        Console.WriteLine();

        Console.WriteLine($"Volume       : {CalculateVolume(element)} m³");
        Console.WriteLine($"Weight       : {CalculateWeight(element)} kg");
        Console.WriteLine($"Surface Area : {CalculateSurfaceArea(element)} m²");
        Console.WriteLine($"Cost         : ${CalculateConcreteCost(element, 100):F2}");

        Console.WriteLine("\n=========================");
    }
}