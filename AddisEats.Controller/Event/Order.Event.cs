namespace AddisEats.Events;

using AddisEats.Entity;

public enum OrderEventType
{
	Created,
	Delivered
}

public sealed record OrderLifecycleEvent(
	string OrderId,
	OrderEventType EventType,
	decimal TotalAmount,
	DateTimeOffset OccurredAt,
	string RecipientChannelPreference,
	string? RecipientAddress = null
);