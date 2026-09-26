
public class Program
{
    public static void Main(string[] args)
    {

        Console.WriteLine("=======================================================");
        // Create a new Beam object
        try
        {
            Beam beam2 = new Beam("Beam 2", 10.0, 5.0, 2.0);
            Console.WriteLine("Beam created successfully.");
            // Display the properties of the beam
            Console.WriteLine($"Beam Name: {beam2.Name}");
            Console.WriteLine($"Beam Length: {beam2.Length}");
            Console.WriteLine($"Beam Width: {beam2.Width}");
            Console.WriteLine($"Beam Height: {beam2.Height}");

            // Calculate and display the volume of the beam
            double volume = beam2.CalculateVolume();
            Console.WriteLine($"Beam Volume: {volume}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error creating beam: {ex.Message}");
        }





        Console.WriteLine("=======================================================");
        Console.WriteLine("Column Properties:");
        Console.WriteLine("=======================================================");

        // Create a new Column object using the constructor

        try
        {
            Column column1 = new Column("Column 1", -8.0, 4.0, 2.0);
            Console.WriteLine("Column created successfully.");
            Console.WriteLine($"Column Name: {column1.Name}");
            Console.WriteLine($"Column Length: {column1.Length}");
            Console.WriteLine($"Column Width: {column1.Width}");
            Console.WriteLine($"Column Height: {column1.Height}");

            // Calculate and display the volume of the column
            double columnVolume = column1.CalculateVolume();
            Console.WriteLine($"Column Volume: {columnVolume}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error creating column: {ex.Message}");
        }




        Console.WriteLine("=======================================================");
        Console.WriteLine("Slab Properties:");
        Console.WriteLine("=======================================================");

        // Create a new Slab object using the constructor
        try
        {
            Slab slab1 = new Slab("Slab 1", 20.0, 10.0, 1.0);
            Console.WriteLine("Slab created successfully.");
            Console.WriteLine($"Slab Name: {slab1.Name}");
            Console.WriteLine($"Slab Length: {slab1.Length}");
            Console.WriteLine($"Slab Width: {slab1.Width}");
            Console.WriteLine($"Slab Height: {slab1.Height}");

            // Calculate and display the volume of the slab
            double slabVolume = slab1.CalculateVolume();
            Console.WriteLine($"Slab Volume: {slabVolume}");

        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error creating slab: {ex.Message}");
        }

    }
}