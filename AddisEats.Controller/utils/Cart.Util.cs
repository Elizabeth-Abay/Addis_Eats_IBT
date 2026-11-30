namespace AddisEats.Util;


using AddisEats.Entity;

public class CartUtil
{
    public static decimal CalculateTotal(List<OrderItemEntity> orders)
    {
        decimal total = 0;

        for (int i = 0; i < orders.Count; i++) { 
            total += orders[i].price;
        }

        return total;
    }


    public static decimal CalculateGrandTotal(decimal total , decimal deliveryFee)
    {
        return total + deliveryFee;
    }
}
