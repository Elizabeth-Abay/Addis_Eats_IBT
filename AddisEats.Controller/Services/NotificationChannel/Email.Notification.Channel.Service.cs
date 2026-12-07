namespace AddisEats.Service;

using System.IO;
using System.Text;
using System.Threading.Tasks;
using AddisEats.DTO;
using AddisEats.Entity;
using AddisEats.Template;

public class EmailNotification : INotificationChannel
{
    private readonly string _baseDirectory;

    public EmailNotification(string? baseDirectory = null)
    {
        _baseDirectory = baseDirectory ?? AppContext.BaseDirectory;
    }

    public string Name => "Email";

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

        var folderName = ".eml";
        var extension = ".eml";

        var targetFolder = Path.Combine(_baseDirectory, folderName);
        Directory.CreateDirectory(targetFolder);

        var messageId = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}_{Guid.NewGuid():N}";
        var filePath = Path.Combine(targetFolder, $"{messageId}{extension}");

        var timestamp = DateTimeOffset.UtcNow;
        var content = FormatEmailContent(n, timestamp);

        await File.WriteAllTextAsync(filePath, content, Encoding.UTF8, ct);

        return Result<string>.Success(messageId);
    }

    private static string FormatEmailContent(INotification n, DateTimeOffset timestamp)
    {
        var (htmlBody, textBody) = EmailTemplate.BuildEmailBodies(n.amount, timestamp);
        var boundary = $"----=_Part_{Guid.NewGuid():N}";

        return $"To: Customer\r\n" +
               $"Subject: AddisEats Order Confirmation\r\n" +
               $"MIME-Version: 1.0\r\n" +
               $"Content-Type: multipart/alternative; boundary=\"{boundary}\"\r\n\r\n" +
               $"--{boundary}\r\n" +
               $"Content-Type: text/plain; charset=utf-8\r\n\r\n" +
               $"{textBody}\r\n\r\n" +
               $"--{boundary}\r\n" +
               $"Content-Type: text/html; charset=utf-8\r\n\r\n" +
               $"{htmlBody}\r\n\r\n" +
               $"--{boundary}--\r\n";
    }
}