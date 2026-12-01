namespace AddisEats.DTO;

using System.ComponentModel.DataAnnotations;


// needed bc the price will be seen from the orderItem table

/// <summary>Represents an item and quantity inside a cart.</summary>
public class OrderItemDTO
{

    /// <summary>Menu item identifier.</summary>
    /// <example>menu-1</example>
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string id {  get; set; }

    /// <summary>Menu item name.</summary>
    /// <example>shiro</example>
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string name { get; set; }

    /// <summary>Quantity requested.</summary>
    /// <example>1</example>
    [Range(1, 100)]
    public int amount { get; set; }
    //public Dictionary<string , string> customOrder { get; set; }

}