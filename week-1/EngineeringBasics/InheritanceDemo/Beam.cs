namespace InheritanceDemo;

public class Beam : StructuralElement
{
    private int _concreteGrade;

    public int ConcreteGrade
    {
        get
        {
            return _concreteGrade;
        }
        set
        {
            if (value >= 20 && value <= 50)
            {
                _concreteGrade = value;
            }
            else
            {
                Console.WriteLine("Concrete grade must be between 20 and 50.");
            }
        }
    }
}