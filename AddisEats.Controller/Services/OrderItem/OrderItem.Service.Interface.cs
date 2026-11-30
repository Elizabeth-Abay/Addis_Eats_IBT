namespace AddisEats.Service;

using AddisEats.DTO;


public interface OrderItemInterface
{
    // given the name it can get the price
    // given orders array it produces the subtotal

    public Task<decimal> CalculateTotal(List<OrderItemDTO> orderItems);
}