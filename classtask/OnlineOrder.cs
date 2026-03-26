namespace classtask;

public class OnlineOrder : Order
{
    private int v;

    public OnlineOrder(int v)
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

        return total + 5m;
        
    }

    public override decimal ApplyDiscount(decimal total)
    {
        if(total >= 100)
        {
            return total - (total * 0.15m);
        }

        else return total;
    }


}
