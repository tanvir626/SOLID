public abstract class Discount
{
    public abstract decimal GetDiscount(decimal total);
}

public class RegularDiscount : Discount
{
    public override decimal GetDiscount(decimal total) => total * 0.1m;
}

public class PremiumDiscount : Discount
{
    public override decimal GetDiscount(decimal total) => total * 0.2m;
}

public class DiscountCalculator
{
    public decimal Calculate(Discount discount, decimal total)
    {
        return discount.GetDiscount(total);
    }
}

class Program
{
    static void Main()
    {
        var calc = new DiscountCalculator();
        Console.WriteLine(calc.Calculate(new RegularDiscount(), 1000));
        Console.WriteLine(calc.Calculate(new PremiumDiscount(), 1000));
    }
}