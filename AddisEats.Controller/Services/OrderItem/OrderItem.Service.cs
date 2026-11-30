namespace AddisEats.Service;

using AddisEats.DTO;

using AddisEats.Model;

using AddisEats.Entity;

public class OrderItemService : OrderItemInterface
{
    // given the name it can get the price
    // given orders array it produces the subtotal

    private readonly OrderItemModelInterface _orderItemModel;
    private readonly ILogger<OrderItemService> _logger;

    public OrderItemService(OrderItemModelInterface _orderItemModel , ILogger<OrderItemService> _logger)
    {
        this._orderItemModel = _orderItemModel;
        this._logger = _logger;
    }

    public async Task<decimal> CalculateTotal(List<OrderItemDTO>? orderItems)
    {
        if (orderItems is null)
        {
            _logger.LogDebug("Order item list was null; returning subtotal 0");
            return 0.00m;
        }
        // orderItems are given , so just take the price and return the total

        if (orderItems is null)
            return 0.00m;

        decimal total = 0.00m;

        foreach (var dto in orderItems)
        {
            if (dto is null || string.IsNullOrWhiteSpace(dto.name) || dto.amount <= 0)
               {
                _logger.LogWarning("Skipping invalid or non-positive order item entry");
                continue; 
            }

            string normalizedName = dto.name.Trim().ToLowerInvariant();
            OrderItemEntity? menuItem = await _orderItemModel.GetByNameAsync(normalizedName);

            if (menuItem is null)
            {
                _logger.LogWarning("Menu item {MenuItemName} not found during total calculation", normalizedName);
                throw new KeyNotFoundException($"Menu item '{dto.name}' was not found.");

            }

            total += menuItem.price * dto.amount;
        }


        _logger.LogInformation("Calculated order subtotal {Subtotal}", total);
        return total;
    }


}