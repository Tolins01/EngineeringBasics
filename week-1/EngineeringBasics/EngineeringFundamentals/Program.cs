internal class Program
{
    private static void Main(string[] args)
    {
Console.WriteLine("================================");
Console.WriteLine("      ENGINEERING PROJECT");
Console.WriteLine("================================");

Console.Write("Enter Project Name: ");
string projectName = Console.ReadLine();

Console.Write("Enter Engineer's Name: ");
string engineerName = Console.ReadLine();

Console.Write("Enter Beam Height (mm): ");
string beamHeight = Console.ReadLine();

Console.Write("Enter Beam Width (mm): ");
string beamWidth = Console.ReadLine();

Console.Write("Enter Beam Length (m): ");
string beamLength = Console.ReadLine();


Console.WriteLine();

Console.WriteLine("======================================");
Console.WriteLine("    ENGINEERING PROJECT REPORT");
Console.WriteLine("======================================");

Console.WriteLine($"Project Name: {projectName}");
Console.WriteLine($"Engineer's Name: {engineerName}");
Console.WriteLine($"Beam Height:{beamHeight} mm");
Console.WriteLine($"Beam Width:{beamWidth} mm");
Console.WriteLine($"Beam Length:{beamLength} m");

Console.ReadLine();
}
}