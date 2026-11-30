namespace AddisEats.Entity;

using AddisEats.DTO;

using System;


public class CartEntity
{
    // the props here shld match the sent json
    // id shld be generated at run time
    public string id { get; init; } = Guid.NewGuid().ToString();
    public decimal totalPrice { get; set; } = 0.00m;
    public decimal grandTotal { get; set; } = 0.00m;
    public decimal deliveryFee { get; set; } =  0.00m;
    public string destinationPlace { get; set; }
    public List<OrderItemDTO> cart { get; set; }
    public string ownerUserId { get; set; } = string.Empty;



    public CartEntity() { }

    public CartEntity( decimal total , decimal grandTotal , decimal deliveryFee , string destinationPlace , List<OrderItemDTO> orders , string ownerUserId = "")
    {
        this.totalPrice = total;
        this.grandTotal = grandTotal;
        this.deliveryFee = deliveryFee;
        this.destinationPlace = destinationPlace;
        this.cart = orders;
        this.ownerUserId = ownerUserId;

    }

}
