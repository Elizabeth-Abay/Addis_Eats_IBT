namespace AddisEats.Service;

using AddisEats.DTO;

using AddisEats.Model;

using AddisEats.Entity;

public class OrderItemService : OrderItemInterface
{
    // given the name it can get the price
    // given orders array it produces the subtotal

    private readonly OrderItemModelInterface _orderItemModel;

    public OrderItemService(OrderItemModelInterface _orderItemModel)
    {
        this._orderItemModel = _orderItemModel;
    }

    public async Task<decimal> CalculateTotal(List<OrderItemDTO>? orderItems)
    {
        // orderItems are given , so just take the price and return the total
        
        if (orderItems is null)
            return 0.00m;

        decimal total = 0.00m;

        foreach (var dto in orderItems)
        {
            if (dto is null || string.IsNullOrWhiteSpace(dto.name) || dto.amount <= 0)
                continue;

            string normalizedName = dto.name.Trim().ToLowerInvariant();
            OrderItemEntity? menuItem = await _orderItemModel.GetByNameAsync(normalizedName);

            if (menuItem is null)
                throw new KeyNotFoundException($"Menu item '{dto.name}' was not found.");

            total += menuItem.price * dto.amount;
        }

        return total;
    }


}