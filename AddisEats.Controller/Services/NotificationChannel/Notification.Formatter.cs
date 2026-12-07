using System.Globalization;
using System.Net;

namespace AddisEats.Service;

public static class NotificationFormatter
{
    public static string FormatEtb(decimal amount)
    {
        // Produces e.g. "ETB 1,250.00" consistently across environments
        return $"ETB {amount.ToString("N2", CultureInfo.InvariantCulture)}";
    }

    public static string FormatDate(DateTimeOffset timestamp)
    {
        // Produces e.g. "Dec 07, 2026"
        return timestamp.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture);
    }

    public static string FormatTime(DateTimeOffset timestamp)
    {
        // Produces e.g. "09:34 PM"
        return timestamp.ToString("hh:mm tt", CultureInfo.InvariantCulture);
    }
}