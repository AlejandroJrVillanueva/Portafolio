using Portafolio.Models;
using System.Net;
using System.Net.Mail;

namespace Portafolio.Services
{
    public interface IServiceEmail
    {
        Task Send(ContactViewModel contact);
    }
    public class EmailGmailServices : IServiceEmail

    {
        private readonly IConfiguration _configuration;

        public EmailGmailServices(IConfiguration configuration)
        {
            this._configuration = configuration;
        }
        public async Task Send(ContactViewModel contact)
        {
            var emailEmitter = _configuration.GetValue<string>("CONFIGURATION_EMAIL:EMAIL");
            var emailPassword = _configuration.GetValue<string>("CONFIGURATION_EMAIL:PASSWORD");
            var emailHost = _configuration.GetValue<string>("CONFIGURATION_EMAIL:HOST");
            var emailPort = _configuration.GetValue<int>("CONFIGURATION_EMAIL:PORT");

            var smptClient = new SmtpClient(emailHost, emailPort);
            smptClient.EnableSsl = true;
            smptClient.UseDefaultCredentials = false;

            smptClient.Credentials = new NetworkCredential(emailEmitter, emailPassword);
            var msg = new MailMessage(emailEmitter,emailEmitter,
                $"The Client {contact.Username} ({contact.Email}) wants to contact you",contact.Message);

            await smptClient.SendMailAsync(msg);
        }
    }
}
