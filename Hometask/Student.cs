namespace Hometask;

public class Student : Person
{
    public Student(string name) : base(name)
    {
    }

    public void Study()
    {
        System.Console.WriteLine($"The {Name} is studying");
    }

}
