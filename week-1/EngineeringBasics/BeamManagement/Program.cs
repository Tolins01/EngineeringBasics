
using BeamModel;
Console.WriteLine("=============================");

Console.WriteLine("================================");
Console.WriteLine("Beam Parameters");
Console.WriteLine("================================");


List<Beam> beams = new List<Beam>();

Beam beam1 = new Beam("Beam 1", 450, 230, 6, 30);

Beam beam2 = new Beam("Beam 2", 500, 250, 8, 35);

Beam beam3 = new Beam("Beam 3", 600, 300, 10, 40);

beams.Add(beam1);
beams.Add(beam2);
beams.Add(beam3);

foreach (Beam beam in beams)
{
    Console.WriteLine("=============================");
    Console.WriteLine("ENGINEERING CHECK REPORT");
    Console.WriteLine("=============================");

    Console.WriteLine($"Beam Name: {beam.Name}");
    Console.WriteLine($"Beam Depth: {beam.Height} mm");
    Console.WriteLine($"Beam Length: {beam.Length} m");
    Console.WriteLine($"Beam Width: {beam.Width} mm");
    Console.WriteLine($"Concrete Grade: {beam.ConcreteGrade}");

    Console.WriteLine("================================");
    Console.WriteLine("  Beam Volume and Self-Weight");
    Console.WriteLine("================================");

    Console.WriteLine($"Beam Volume: {beam.CalculateVolume():F2} m³");
    Console.WriteLine($"Beam Self-Weight: {beam.CalculateSelfWeight():F2} kN");

    Console.WriteLine("=============================");
}



