Console.WriteLine("================================");
Console.WriteLine("Beam Volume Calculator");
Console.WriteLine("================================");

Console.Write("Enter Beam Height (mm): ");
string beamHeight = Console.ReadLine();

Console.Write("Enter Beam Width (mm): ");
string beamWidth = Console.ReadLine();

Console.Write("Enter Beam Length (m): ");
string beamLength = Console.ReadLine();

Console.WriteLine("================================");
Console.WriteLine("  Calculated Beam Volume");
Console.WriteLine("================================");

double height = double.TryParse(beamHeight, out double h) ? h / 1000 : 0;
double width = double.TryParse(beamWidth, out double w) ? w / 1000 : 0;
double length = double.TryParse(beamLength, out double l) ? l : 0;

double volume = height * width * length;

volume = Math.Round(volume, 3); // Round the volume to 3 decimal places

Console.WriteLine($"Height: {height} m");
Console.WriteLine($"Width: {width} m");
Console.WriteLine($"Length: {length} m");

Console.WriteLine($"Volume = {height} × {width} × {length}");

Console.WriteLine("================================");
Console.WriteLine($"Beam Volume: {volume} m³");
Console.WriteLine("================================");

