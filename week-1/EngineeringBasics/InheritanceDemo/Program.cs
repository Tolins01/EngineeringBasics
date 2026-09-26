namespace InheritanceDemo;

internal class Program
{
    private static void Main()
    {
        EngineeringCalculation calculator = new EngineeringCalculation();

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

        Slab slab = new Slab();
        slab.Name = "S1";
        slab.Height = 200;
        slab.Width = 6000;
        slab.Length = 12;

        Foundation foundation = new Foundation();
        foundation.Name = "F1";
        foundation.Height = 500;
        foundation.Width = 500;
        foundation.Length = 5;

        calculator.DisplayStructuralElementProperties(foundation);
        calculator.DisplayStructuralElementProperties(beam);
        calculator.DisplayStructuralElementProperties(column);
        calculator.DisplayStructuralElementProperties(slab);
    }
}
