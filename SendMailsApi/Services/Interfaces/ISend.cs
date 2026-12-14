using SendMailsApi.Models.DTOs;

namespace SendMailsApi.Services.Interfaces
{
    public interface ISend
    {
        void SendMail(SendMailDTO sendMailDto);
    }
}
