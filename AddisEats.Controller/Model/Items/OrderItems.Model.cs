namespace AddisEats.Model;

using AddisEats.Data;

using AddisEats.Entity;


// will do interaction with order model
// when an order gets added 
// we need to create an order entity then use that to save
// but orders when they come we will already change it to order entity so its ok


public class OrderItemModel : OrderItemModelInterface
{

    public OrderItemModel() { }

    public async Task<List<OrderItemEntity>> GetAllAsync(CancellationToken ct = default)
    {
        List<OrderItemEntity> orderItems = OrderTable.menuItems;

        return orderItems;

    }


    public async Task<OrderItemEntity?> GetByNameAsync(string name, CancellationToken ct = default)
    {
        string normalized = name.Trim().ToLowerInvariant();

        OrderItemEntity? foundItem = OrderTable.menuItems.FirstOrDefault(order => order.name == normalized);

        return foundItem;
    }
    //Task<bool> UpdateAsync(OrderRecord order, CancellationToken ct = ctoken);
    //Task<bool> DeleteAsync(int id, CancellationToken ct = ctoken);
}
