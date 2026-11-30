namespace AddisEats.DTO;


/// <summary>Payload sent when creating a cart/order.</summary>
public class CartDTO
{
    // when a cart gets created this is the sent


    /// <summary>Delivery area in Addis Ababa.</summary>
    /// <example>Bole</example>
    public string destinationPlace { get; set; }

    /// <summary>List of items in the cart.</summary>
    public List<OrderItemDTO> cart { get; set; }
}