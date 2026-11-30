namespace AddisEats.Data;

using AddisEats.Entity;


public class OrderTable
{
    public static List<OrderItemEntity> menuItems = new List<OrderItemEntity> {
        new OrderItemEntity(name : "shiro", price: 400.00m),
        new OrderItemEntity(name : "beyaynet", price: 600.00m),
        new OrderItemEntity(name : "kitfo", price: 4300.00m),
        new OrderItemEntity(name : "doro", price: 4900.00m),
    };

    // this holds the truth for price

    //static bool AddOrder(OrderEntity order)
    //{
    //    int lenBefore = orders.Count;
    //    orders.Add(order);

    //    return (lenBefore < orders.Count);
    //}


  
}