namespace MethodOverloadingDemo;
using InheritanceDemo;

public class OverloadingEngineeringCalculator
{


    public double CalculateVolume(Beam beam)
    {
        // Method to calculate the volume of a Beam
        return beam.Height * beam.Width * beam.Length;
    }

    public double CalculateVolume(Column column)
    {
        // Method to calculate the volume of a Column
        return column.Height * column.Width * column.Length;
    }

    public double CalculateVolume(double height,
                                 double width,
                                 double length)
    {
        // Method to calculate the volume of a rectangular prism
        return height * width * length;
    }
}