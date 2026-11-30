namespace AddisEats.Entity;

using System;


public class OrderItemEntity
{
    // this are the things that wont change according to order
    public string id { get; set; } = Guid.NewGuid().ToString();
    public string name { get; set; }
    public decimal price { get; set; }


    //public Dictionary<string , decimal> customOrder = new Dictionary<string, decimal>
    //{
    //    {"egg" , 70.00m},
    //    { "red injera" : 60.00m},
    //}


    public OrderItemEntity() { }

    public OrderItemEntity(string name , decimal price )
    {
        this.name = name;
        this.price = price;

    }

}