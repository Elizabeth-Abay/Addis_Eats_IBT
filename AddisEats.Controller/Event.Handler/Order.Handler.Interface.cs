namespace AddisEats.Service.Handler;

using AddisEats.DTO;
using AddisEats.Entity;
using AddisEats.Events;
using Microsoft.Extensions.Logging;

public interface IOrderEventHandler
{
    Task HandleAsync(OrderLifecycleEvent orderEvent, CancellationToken ct = default);
}