namespace BIM.Core.Models;

public class Beam
{
    public string Name { get; set; } = "";

    public double Height { get; set; }

    public double Width { get; set; }

    public double Length { get; set; }

    public double ConcreteGrade { get; set; }

    public Beam()
    {

    }

    public Beam(
        string name,
        double height,
        double width,
        double length,
        double concreteGrade)
    {
        Name = name;
        Height = height;
        Width = width;
        Length = length;
        ConcreteGrade = concreteGrade;
    }

    public double CalculateVolume()
    {
        return (Height / 1000) *
               (Width / 1000) *
               Length;
    }

    public double CalculateSelfWeight()
    {
        double density = ConcreteGrade >= 25 ? 2400 : 2200;

        return CalculateVolume() *
               density *
               9.81 /
               1000;
    }
}