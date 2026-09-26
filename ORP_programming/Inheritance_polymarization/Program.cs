using System.Linq.Expressions;

class Program
{
    static void Main(string[] args)
    {
        Beam beam = new Beam("B1", "Concrete", 6, 0.3, 0.4);
      
        Column column= new Column("C1", "Concrete", 4, 0.3,0.3);
       
       

        BuildingElement element1 = column;

        BuildingElement element2 = beam;

        IweightCalculator weightCalculator = beam;
    

        BuildingElement[] elements =
        {
            beam, 
            column
        };

        foreach (BuildingElement element in elements)
        {
            element.DisplayInfo();
        };
    }
}