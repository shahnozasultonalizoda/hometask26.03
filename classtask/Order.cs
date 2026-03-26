namespace classtask;

public abstract class Order
{
    public decimal OrderNumber {get; set;}


    public List<Product>  products = new List<Product>();

     public abstract decimal CalculateTotal();

     public virtual decimal ApplyDiscount(decimal total)
    {
        if(total >= 100)
        {
            return total - (total * 0.10m);
        }

        else return total;
    }

    public void PrintOrderInfo()
    {
        decimal total = CalculateTotal();
        decimal finalPrice = ApplyDiscount(total);

        System.Console.WriteLine($"{OrderNumber} {finalPrice}");
    }
}
