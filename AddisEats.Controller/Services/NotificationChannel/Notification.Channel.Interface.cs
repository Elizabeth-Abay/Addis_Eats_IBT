namespace AddisEats.Service;

using System.Threading.Tasks;

using AddisEats.DTO;


using AddisEats.Entity;

public interface INotificationChannel
{
    public string Name { get; }
    public bool CanHandle(Recipient r);
    public Task<Result<string>> SendAsync(INotification n, CancellationToken ct);

}