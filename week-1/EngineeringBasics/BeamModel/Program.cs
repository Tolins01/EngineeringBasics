using BeamModel;

Console.WriteLine("=============================");

Console.WriteLine("================================");
Console.WriteLine("Beam Parameters");
Console.WriteLine("================================");


Console.Write("Enter Beam Height (mm): ");
string beamHeight = Console.ReadLine() ?? "";

Console.Write("Enter Beam Width (mm): ");
string beamWidth = Console.ReadLine() ?? "";

Console.Write("Enter Beam Length (m): ");
string beamLength = Console.ReadLine() ?? "";

Console.Write("Enter Concrete Grade (e.g., int C20/25): ");
string concreteGradeInput = Console.ReadLine() ?? "";


Console.WriteLine("================================");
Console.WriteLine("  Beam Dimensions");
Console.WriteLine("================================");

double height = double.TryParse(beamHeight, out double h) ? h : 0;
double width = double.TryParse(beamWidth, out double w) ? w : 0;
double length = double.TryParse(beamLength, out double l) ? l : 0;
double concreteGrade = double.TryParse(concreteGradeInput, out double grade) ? grade : 0;


Console.WriteLine("=============================");
Console.WriteLine("ENGINEERING CHECK REPORT");
Console.WriteLine("=============================");



Beam beam1 = new Beam("Beam 1", height, width, length, concreteGrade);


Console.WriteLine($"Beam Name: {beam1.Name}");
Console.WriteLine($"Beam Depth: {beam1.Height} mm");
Console.WriteLine($"Beam Width: {beam1.Width} mm");
Console.WriteLine($"Concrete Grade: {beam1.ConcreteGrade}");

Console.WriteLine($"Beam Volume: {beam1.CalculateVolume():F2} m³");
Console.WriteLine($"Beam Self-Weight: {beam1.CalculateSelfWeight():F2} kN");

Console.WriteLine("=============================");




