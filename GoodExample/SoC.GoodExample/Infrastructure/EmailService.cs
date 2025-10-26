using System.Net.Mail;
using System.Text;
using SoC.GoodExample.Models;

namespace SoC.GoodExample.Infrastructure
{
    // ✅ GOOD: Email service handles ONLY email concerns
    // Can be easily mocked for testing
    public class EmailService : IEmailService
    {
        private readonly string _smtpHost;
        private readonly int _smtpPort;
        private readonly string _fromAddress;

        public EmailService(string smtpHost, int smtpPort, string fromAddress)
        {
            _smtpHost = smtpHost;
            _smtpPort = smtpPort;
            _fromAddress = fromAddress;
        }

        public void SendOrderConfirmation(Order order)
        {
            var emailBody = BuildOrderConfirmationBody(order);
            SendEmail(order.CustomerEmail, $"Order Confirmation #{order.Id}", emailBody);
        }

        public void SendWelcomeEmail(string email, string fullName)
        {
            var emailBody = $"Hello {fullName},\n\nWelcome to our platform!\n\nBest regards,\nThe Team";
            SendEmail(email, "Welcome!", emailBody);
        }

        private string BuildOrderConfirmationBody(Order order)
        {
            var body = new StringBuilder();
            body.AppendLine($"Dear {order.CustomerName},");
            body.AppendLine($"\nYour order #{order.Id} has been received!");
            body.AppendLine($"\nOrder Details:");

            foreach (var item in order.Items)
            {
                body.AppendLine($"- {item.ProductName}: {item.Quantity} x ${item.UnitPrice} = ${item.Subtotal}");
            }

            body.AppendLine($"\nTotal Amount: ${order.TotalAmount}");
            body.AppendLine($"\nThank you for your order!");

            return body.ToString();
        }

        private void SendEmail(string to, string subject, string body)
        {
            try
            {
                using (var smtpClient = new SmtpClient(_smtpHost, _smtpPort))
                {
                    smtpClient.EnableSsl = true;

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(_fromAddress),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = false
                    };

                    mailMessage.To.Add(to);
                    smtpClient.Send(mailMessage);
                }
            }
            catch (Exception ex)
            {
                // Log error (in real app, use proper logging)
                Console.WriteLine($"Email failed: {ex.Message}");
            }
        }
    }
}
