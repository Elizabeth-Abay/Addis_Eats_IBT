namespace AddisEats.Model;

using AddisEats.Data;

using AddisEats.Entity;


// will do interaction with order model
// when an order gets added 
// we need to create an order entity then use that to save
// but orders when they come we will already change it to order entity so its ok

/// <summary>Handles read access to menu items.</summary>
public class OrderItemModel : OrderItemModelInterface
{

    private readonly ILogger<OrderItemModel> _logger;
    public OrderItemModel(ILogger<OrderItemModel> _logger) { 
        this._logger = _logger;
    }


    /// <summary>Returns all available menu items.</summary>
    public async Task<List<OrderItemEntity>> GetAllAsync(CancellationToken ct = default)
    {
        List<OrderItemEntity> orderItems = OrderTable.menuItems;
        _logger.LogDebug("Menu store returned {MenuCount} items", orderItems.Count);

        return orderItems;

    }

    /// <summary>Finds a menu item by normalized name.</summary>
    public async Task<OrderItemEntity?> GetByNameAsync(string name, CancellationToken ct = default)
    {
        string normalized = name.Trim().ToLowerInvariant();

        OrderItemEntity? foundItem = OrderTable.menuItems.FirstOrDefault(order => order.name == normalized);

        _logger.LogDebug("Menu store lookup for {MenuItemName} returned {Found}", normalized, foundItem is not null);

        return foundItem;
    }
    //Task<bool> UpdateAsync(OrderRecord order, CancellationToken ct = ctoken);
    //Task<bool> DeleteAsync(int id, CancellationToken ct = ctoken);
}
