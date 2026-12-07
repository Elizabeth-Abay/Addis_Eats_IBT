using AddisEats.Authorization;
using AddisEats.Entity;
using AddisEats.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Hubs;

[Authorize]
public sealed class OrderHub : Hub
{
    private readonly CartServiceInterface _cartService;
    private readonly IAuthorizationService _authorizationService;

    public OrderHub(
        CartServiceInterface cartService,
        IAuthorizationService authorizationService)
    {
        _cartService = cartService;
        _authorizationService = authorizationService;
    }

    public static string GroupName(string orderId) => $"order:{orderId}";

    public async Task SubscribeToOrder(string orderId)
    {
        if (string.IsNullOrWhiteSpace(orderId))
        {
            throw new HubException("An order ID is required.");
        }

        var order = await _cartService.GetOne(orderId);
        if (order is null)
        {
            throw new HubException("Order was not found.");
        }

        var authorization = await _authorizationService
            .AuthorizeAsync(Context.User!, order, "CanAccessCart");

        if (!authorization.Succeeded)
        {
            throw new HubException("You cannot access this order.");
        }

        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            GroupName(orderId));
    }
}