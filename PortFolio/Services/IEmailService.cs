using System.Net;
using System.Net.Mail;


namespace PortFolio.Services
{
    public interface IEmailService
    {
        Task SendContactEmailAsync(string name, string email, string mobile, string message);
    }


    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendContactEmailAsync(string name, string email, string mobile, string message)
        {
            var smtpHost = _config["Email:SmtpHost"];
            var smtpPort = int.Parse(_config["Email:SmtpPort"]);
            var smtpUser = _config["Email:SmtpUser"];
            var smtpPass = _config["Email:SmtpPass"];
            var fromEmail = _config["Email:FromEmail"];
            var toEmail = _config["Email:ToEmail"];

            using var client = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(smtpUser, smtpPass),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(fromEmail),
                Subject = $"New Portfolio Contact from {name}",
                Body = $"Name: {name}\nEmail: {email}\nMobile: {mobile ?? "N/A"}\nMessage:\n{message}",
                IsBodyHtml = false
            };
            mailMessage.To.Add(toEmail);

            await client.SendMailAsync(mailMessage);
        }
    }
    
}
