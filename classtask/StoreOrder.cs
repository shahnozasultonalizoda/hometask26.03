namespace classtask;

public class StoreOrder : Order
{
    private int v;

    public StoreOrder(int v)
    {
        this.v = v;
    }


    public override decimal CalculateTotal()
    {
        decimal total = 0;
        foreach (var item in products)
        {
            total += item.Price * item.Quantity;
        }

        return total;
    }

    public override decimal ApplyDiscount(decimal total)
    {
        if(total >= 100)
        {
            return total - (total * 0.10m);
        }

        else return total;
    }


}
