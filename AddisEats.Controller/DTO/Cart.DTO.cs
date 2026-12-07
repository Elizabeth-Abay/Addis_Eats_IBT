using System.ComponentModel.DataAnnotations;


namespace AddisEats.DTO;

public class CartDTO
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string destinationPlace { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    [MaxLength(100)]
    public List<OrderItemDTO> cart { get; set; } = [];


    public string channelPreference { get; set; } = "Sms";
}