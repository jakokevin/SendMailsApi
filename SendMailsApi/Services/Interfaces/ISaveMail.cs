using SendMailsApi.Models.DTOs;

namespace SendMailsApi.Services.Interfaces
{
    public interface ISaveMail
    {
        void Save(SendMailDTO sendMailDto);
    }
}