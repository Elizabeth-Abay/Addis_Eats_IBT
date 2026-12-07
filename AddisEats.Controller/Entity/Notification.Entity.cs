using AddisEats.Events;

public interface INotification
{
    decimal amount { get; set; }
    OrderEventType EventType { get; set; }
    DateTimeOffset Timestamp { get; set; }
}

public sealed class OrderNotification : INotification
{
    public decimal amount { get; set; }
    public OrderEventType EventType { get; set; }
    public DateTimeOffset Timestamp { get; set; }
}