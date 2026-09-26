public class EncapsulationDemo
{
    public static void Main(string[] args)
    {
        Beam beam = new Beam();

        beam.Height = -500;

        Console.WriteLine(beam.Height);
    }
}
