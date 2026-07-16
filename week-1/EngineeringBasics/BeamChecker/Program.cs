internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("================================");
        Console.WriteLine("Beam Checker");
        Console.WriteLine("================================");


        Console.Write("Enter Beam Height (mm): ");
        string beamHeight = Console.ReadLine() ?? "";

        Console.Write("Enter Beam Width (mm): ");
        string beamWidth = Console.ReadLine() ?? "";

        Console.Write("Enter Beam Length (m): ");
        string beamLength = Console.ReadLine() ?? "";


        Console.WriteLine("================================");
        Console.WriteLine("  Beam Dimensions");
        Console.WriteLine("================================");

        double height = double.TryParse(beamHeight, out double h) ? h : 0;
        double width = double.TryParse(beamWidth, out double w) ? w : 0;


        Console.WriteLine("================================");
        Console.Write("Enter Concrete Grade (e.g., int C20/25): ");
        Console.WriteLine("================================");
        double concreteGrade = double.TryParse(Console.ReadLine(), out double grade) ? grade : 0;


        Console.WriteLine("=============================");
        Console.WriteLine("ENGINEERING CHECK REPORT");
        Console.WriteLine("=============================");

        Console.WriteLine($"Beam Depth: {height} mm");
        Console.WriteLine($"Status: {ConcreteHeightChecker(height)}");

        Console.WriteLine($"Beam Width: {width} mm");
        Console.WriteLine($"Status: {ConcreteWidthChecker(width)}");

        Console.WriteLine($"Concrete Grade: {concreteGrade}");
        Console.WriteLine($"Status: {ConcreteGradeChecker(concreteGrade)}");

        Console.WriteLine("=============================");

    }

    static string ConcreteGradeChecker(double concreteGrade)
    {
        if (concreteGrade < 25)
        {
            return "Concrete grade may not be suitable for reinforced concrete members.";
        }
        else
        {
            return "Concrete grade is suitable.";
        }
    }


    static string ConcreteHeightChecker(double height)
    {
        if (height <= 450)
        {
            return "Beam is shallow. Consider increasing the depth.";
        }
        else
        {
            return "Beam depth is adequate.";
        }
    ;
    }



    static string ConcreteWidthChecker(double width)
    {
        if (width <= 230)
        {
            return "Beam width is below the recommended minimum.";
        }
        else
        {
            return "Beam width is acceptable.";
        }
    }
}