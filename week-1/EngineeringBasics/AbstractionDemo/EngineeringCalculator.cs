public class EngineeringCalculator
{
    public double CalculateVolume(Beam beam)
    {
        return beam.Height / 1000 * (beam.Width / 1000) * beam.Length;
    }

    public double CalculateWeight(Beam beam)
    {
        const double density = 2400; // kg/m³ for concrete
        return CalculateVolume(beam) * density;
    }

}