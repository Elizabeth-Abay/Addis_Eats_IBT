namespace AddisEats.Service;

using System.IO;
using System.Text;
using System.Threading.Tasks;
using AddisEats.DTO;
using AddisEats.Entity;
using AddisEats.Template;

public class SmsNotification : INotificationChannel
{
    private readonly string _baseDirectory;

    public SmsNotification(string? baseDirectory = null)
    {
        _baseDirectory = baseDirectory ?? AppContext.BaseDirectory;
    }

    public string Name => "Sms";

    public bool CanHandle(Recipient r)
    {
        if (r == null) return false;

        return string.Equals(r.ChannelPreference, this.Name, StringComparison.OrdinalIgnoreCase);
    }

    public async Task<Result<string>> SendAsync(INotification n, CancellationToken ct)
    {
        if (n == null)
        {
            return Result<string>.Failure("Notification cannot be null.");
        }

        ct.ThrowIfCancellationRequested();

        var folderName = ".sms";
        var extension = ".sms";

        var targetFolder = Path.Combine(_baseDirectory, folderName);
        Directory.CreateDirectory(targetFolder);

        var smsId = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}_{Guid.NewGuid():N}";
        var filePath = Path.Combine(targetFolder, $"{smsId}{extension}");

        var timestamp = DateTimeOffset.UtcNow;
        var content = FormatSmsContent(n, timestamp);

        await File.WriteAllTextAsync(filePath, content, Encoding.UTF8, ct);

        return Result<string>.Success(smsId);
    }

    private static string FormatSmsContent(INotification n, DateTimeOffset timestamp)
    {
        var smsBody = SmsTemplate.BuildSmsBody(n.amount, timestamp);
        return $"To: Customer\nBody: {smsBody}";
    }
}