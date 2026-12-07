namespace AddisEats.Template;

using AddisEats.Service;

public static class SmsTemplate
{
    public static string BuildSmsBody(decimal amount, DateTimeOffset timestamp)
    {
        var formattedAmount = NotificationFormatter.FormatEtb(amount);
        var formattedDate = NotificationFormatter.FormatDate(timestamp);
        var formattedTime = NotificationFormatter.FormatTime(timestamp);

        return $"AddisEats: Your order payment of {formattedAmount} was confirmed on {formattedDate} at {formattedTime}. Thank you!";
    }
}