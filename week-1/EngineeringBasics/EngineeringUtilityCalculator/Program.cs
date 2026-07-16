using System.Reflection.Metadata.Ecma335;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("================================");
        Console.WriteLine(" Engineering Utility Calculator");
        Console.WriteLine("================================");
        Console.WriteLine();

        Console.WriteLine("================================");
        Console.WriteLine("     Input Project Parameters");
        Console.WriteLine("================================");

        Console.Write("Enter Beam Height (mm): ");
        string beamHeight = Console.ReadLine();

        Console.Write("Enter Beam Width (mm): ");
        string beamWidth = Console.ReadLine();

        Console.Write("Enter Beam Length (m): ");
        string beamLength = Console.ReadLine();

        Console.Write("Enter Slab Width (m): ");
        string slabWidth = Console.ReadLine();

        Console.Write("Enter Slab Length (m): ");
        string slabLength = Console.ReadLine();

        double slabW = double.TryParse(slabWidth, out double sh) ? sh : 0;
        double slabL = double.TryParse(slabLength, out double sw) ? sw : 0;

        double bHeight = double.TryParse(beamHeight, out double h) ? h / 1000 : 0;
        double bWidth = double.TryParse(beamWidth, out double w) ? w / 1000 : 0;
        double bLength = double.TryParse(beamLength, out double l) ? l : 0;

       Console.WriteLine();
       Console.WriteLine("====================================");
       Console.WriteLine("   ENGINEERING UTILITY CALCULATOR");
       Console.WriteLine("====================================");
       Console.WriteLine();
       Console.WriteLine($"1. Beam Volume: {CalculateBeamVolume(bHeight, bWidth, bLength)} m³");
       Console.WriteLine($"2. Slab Area: {CalculateSlabArea(slabL, slabW)} m²");
       Console.WriteLine($"3. Beam Self Weight: {BeamSelfWeight(CalculateBeamVolume(bHeight, bWidth, bLength))} kN");
       Console.WriteLine();
       Console.WriteLine("====================================");

    }
      static double CalculateBeamVolume(double height, double width, double length)
        {
            double volume = height * width * length;
            volume = Math.Round(volume, 3); // Round the volume to 3 decimal places
            return volume;
        }

        static double BeamSelfWeight(double volume)
        {
            double concreteDensity = 24; // KN/m³
            // Implementation for calculating beam self-weight
            double selfweight = volume * concreteDensity;
            selfweight = Math.Round(selfweight, 3);
            return selfweight;
        }


        static double CalculateSlabArea(double length, double width)
        {
            double area = length * width;
            area = Math.Round(area, 3); // Round the area to 3 decimal places
            return area;
        }


        static int PowerCalculator(int baseNum, int exponent)
        {
            int result = 1;
            for (int i = 0; i < exponent; i++)
            {
                result *= baseNum;
            }
            return result;
        }

    
}









