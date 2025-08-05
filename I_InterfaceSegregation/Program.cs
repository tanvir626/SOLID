public interface IWork
{
    void Work();
}

public interface IEat
{
    void Eat();
}

public class Human : IWork, IEat
{
    public void Work() => Console.WriteLine("Human working");
    public void Eat() => Console.WriteLine("Human eating");
}

public class Robot : IWork
{
    public void Work() => Console.WriteLine("Robot working");
}

class Program
{
    static void Main()
    {
        IWork worker = new Human();
        worker.Work();

        IWork robot = new Robot();
        robot.Work();
    }
}