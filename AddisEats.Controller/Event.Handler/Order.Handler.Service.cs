namespace AddisEats.Service.Handler;

using AddisEats.Hubs;
using Microsoft.AspNetCore.SignalR;

using AddisEats.DTO;
using AddisEats.Entity;
using AddisEats.Events;
using Microsoft.Extensions.Logging;


public sealed class OrderNotificationEventHandler : IOrderEventHandler
{
    private readonly IEnumerable<INotificationChannel> _channels;
    private readonly ILogger<OrderNotificationEventHandler> _logger;
    private readonly IHubContext<OrderHub> _hubContext;

    public OrderNotificationEventHandler(
    IEnumerable<INotificationChannel> channels,
    ILogger<OrderNotificationEventHandler> logger,
    IHubContext<OrderHub> hubContext)
    {
        _channels = channels;
        _logger = logger;
        _hubContext = hubContext;
    }

    public async Task HandleAsync(OrderLifecycleEvent orderEvent, CancellationToken ct = default)
    {
        var recipient = new Recipient
        {
            ChannelPreference = orderEvent.RecipientChannelPreference
        };

        var matchingChannels = _channels.Where(c => c.CanHandle(recipient)).ToList();
        if (matchingChannels.Count == 0)
        {
            _logger.LogWarning(
                "No notification channel matched preference '{Preference}' for Order {OrderId}",
                orderEvent.RecipientChannelPreference,
                orderEvent.OrderId);
            return;
        }

        INotification notification = new OrderNotification
        {
            amount = orderEvent.TotalAmount,
            EventType = orderEvent.EventType,
            Timestamp = orderEvent.OccurredAt
        };

        foreach (var channel in matchingChannels)
        {
            var result = await channel.SendAsync(notification, ct);

            await _hubContext.Clients
            .Group(OrderHub.GroupName(orderEvent.OrderId))
            .SendAsync("OrderStatusChanged", new
            {
                orderEvent.OrderId,
                status = orderEvent.EventType.ToString(),
                orderEvent.TotalAmount,
                occurredAt = orderEvent.OccurredAt
            }, ct);

            if (result.IsSuccess)
            {
                _logger.LogInformation(
                    "Sent {EventType} notification for Order {OrderId} via {Channel} (MessageId: {MessageId})",
                    orderEvent.EventType,
                    orderEvent.OrderId,
                    channel.Name,
                    result.Value);
            }
            else
            {
                _logger.LogWarning(
                    "Failed {EventType} notification for Order {OrderId} via {Channel}: {Error}",
                    orderEvent.EventType,
                    orderEvent.OrderId,
                    channel.Name,
                    result.Error);
            }
        }
    }
}