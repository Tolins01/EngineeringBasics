namespace InheritanceDemo;
public class Foundation : StructuralElement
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
            if (value >= 50)
            {
                _concreteGrade = value;
            }
            else
            {
                Console.WriteLine("Concrete grade must be 50 or higher.");
            }
        }
    }
}