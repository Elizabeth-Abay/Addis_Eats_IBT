namespace AddisEats.Template;

using System.Net;
using AddisEats.Service;

public static class EmailTemplate
{
    public static (string HtmlBody, string TextBody) BuildEmailBodies(
        decimal amount,
        DateTimeOffset timestamp)
    {
        var formattedAmount = NotificationFormatter.FormatEtb(amount);
        var formattedDate = NotificationFormatter.FormatDate(timestamp);
        var formattedTime = NotificationFormatter.FormatTime(timestamp);

        var safeAmount = WebUtility.HtmlEncode(formattedAmount);
        var safeDate = WebUtility.HtmlEncode(formattedDate);
        var safeTime = WebUtility.HtmlEncode(formattedTime);

        var textBody = $"""
            Dear Customer,

            Your AddisEats order has been confirmed. Here are your transaction details:

            - Amount: {formattedAmount}
            - Date: {formattedDate}
            - Time: {formattedTime}

            Thank you for ordering with AddisEats!
            """;

        var htmlBody = $"""
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="UTF-8" />
              <meta name="viewport" content="width=device-width, initial-scale=1.0" />
              <title>Order Confirmation</title>
            </head>
            <body style="margin: 0; padding: 24px; background-color: #f7f4ef; font-family: Arial, Helvetica, sans-serif; color: #2b2118;">
              <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="max-width: 520px; margin: 0 auto; background-color: #ffffff; border: 1px solid #e6dccf; border-radius: 8px; overflow: hidden;">
                <tr>
                  <td style="background-color: #4a2c18; padding: 20px 24px; color: #f6c453; font-size: 20px; font-weight: bold;">
                    AddisEats
                  </td>
                </tr>
                <tr>
                  <td style="padding: 24px;">
                    <p style="margin: 0 0 16px; font-size: 16px;">Dear Customer,</p>
                    <p style="margin: 0 0 20px; font-size: 15px; line-height: 1.5;">
                      Your order has been confirmed. Here are your summary details:
                    </p>

                    <table role="presentation" width="100%" cellspacing="0" cellpadding="10" style="background-color: #fcf9f4; border: 1px solid #eadfd0; border-radius: 6px; font-size: 14px;">
                      <tr>
                        <td style="color: #6e5a49; font-weight: bold; border-bottom: 1px solid #eadfd0;">Amount</td>
                        <td style="text-align: right; font-weight: bold; color: #2b2118; border-bottom: 1px solid #eadfd0;">{safeAmount}</td>
                      </tr>
                      <tr>
                        <td style="color: #6e5a49; font-weight: bold; border-bottom: 1px solid #eadfd0;">Date</td>
                        <td style="text-align: right; color: #2b2118; border-bottom: 1px solid #eadfd0;">{safeDate}</td>
                      </tr>
                      <tr>
                        <td style="color: #6e5a49; font-weight: bold;">Time</td>
                        <td style="text-align: right; color: #2b2118;">{safeTime}</td>
                      </tr>
                    </table>

                    <p style="margin: 24px 0 0; font-size: 14px; color: #6e5a49;">
                      Thank you for ordering with AddisEats!
                    </p>
                  </td>
                </tr>
              </table>
            </body>
            </html>
            """;

        return (htmlBody, textBody);
    }
}