namespace AddisEats.DTO;

public class CartDTO
{
    // when a cart gets created this is the sent
    public string destinationPlace { get; set; }
    public List<OrderItemDTO> cart { get; set; }
}