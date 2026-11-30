namespace AddisEats.DTO;


// needed bc the price will be seen from the orderItem table
public class OrderItemDTO
{
    public string id {  get; set; }
    public string name { get; set; }
    public int amount { get; set; }
    //public Dictionary<string , string> customOrder { get; set; }

}