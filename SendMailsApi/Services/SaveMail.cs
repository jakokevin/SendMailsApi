using SendMailsApi.Data;
using SendMailsApi.Models;
using SendMailsApi.Models.DTOs;
using SendMailsApi.Services.Interfaces;

namespace SendMailsApi.Services
{
    public class SaveMail : ISaveMail
    {
        private readonly SendmailContext _context;

        public SaveMail(SendmailContext context)
        {
            _context = context;
        }

        public void Save(SendMailDTO sendMailDto)
        {
            var email = new Email
            {
                Id = Guid.NewGuid(),
                To = sendMailDto.To,
                Subject = sendMailDto.Subject,
                Body = sendMailDto.Body
            };

            _context.Emails.Add(email);
            _context.SaveChanges();
        }
    }
}