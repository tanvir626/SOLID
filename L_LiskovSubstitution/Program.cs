public abstract class Bird
{
    public abstract void Fly();
}

public class Sparrow : Bird
{
    public override void Fly() => Console.WriteLine("Sparrow flying");
}

public class Ostrich : Bird
{
    public override void Fly() => throw new NotSupportedException("Ostrich cannot fly");
}

class Program
{
    static void Main()
    {
        Bird sparrow = new Sparrow();
        sparrow.Fly();

        // Bird ostrich = new Ostrich(); // Violates LSP
        // ostrich.Fly();
    }
}