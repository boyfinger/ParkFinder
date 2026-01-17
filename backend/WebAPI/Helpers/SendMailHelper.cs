using MailKit.Net.Smtp;
using MimeKit;

namespace Presentation.Helpers
{
    public class SendMailHelper
    {
        public static async Task SendEmail(string sender, string receiver, string subject, string password, string body)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("ParkFinder", sender));
            message.To.Add(MailboxAddress.Parse(receiver));
            message.Subject = subject;

            message.Body = new TextPart("plain")
            {
                Text = body
            };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync("smtp.gmail.com", 587, false);
            await smtp.AuthenticateAsync(sender, password);
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }
    }
}
