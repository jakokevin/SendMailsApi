using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using SendMailsApi.Models.DTOs;
using SendMailsApi.Services.Interfaces;

namespace SendMailsApi.Services
{
    public class Send : ISend
    {
        private readonly IConfiguration _configuration;
        private readonly ISaveMail _saveMail;

        public Send(
            IConfiguration configuration,
            ISaveMail saveMail)
        {
            _configuration = configuration;
            _saveMail = saveMail;
        }

        public void SendMail(SendMailDTO sendMailDto)
        {
            var email = new MimeMessage();

            email.From.Add(MailboxAddress.Parse(
                _configuration.GetSection("EmailSettings:EmailUsername").Value!));

            email.To.Add(MailboxAddress.Parse(sendMailDto.To));

            email.Subject = sendMailDto.Subject;

            email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = sendMailDto.Body
            };

            using var smtp = new SmtpClient();

            smtp.Connect(
                _configuration.GetSection("EmailSettings:EmailHost").Value!,
                587,
                SecureSocketOptions.StartTls);

            smtp.Authenticate(
                _configuration.GetSection("EmailSettings:EmailUsername").Value!,
                _configuration.GetSection("EmailSettings:EmailPassword").Value!);

            smtp.Send(email);

            smtp.Disconnect(true);

          
            _saveMail.Save(sendMailDto);
        }
    }
}
