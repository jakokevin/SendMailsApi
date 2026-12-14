using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SendMailsApi.Models.DTOs;
using SendMailsApi.Services.Interfaces;

namespace SendMailsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SendMailController : ControllerBase
    {
        private readonly ISend send;

        public SendMailController(ISend send)
        {
            this.send = send;
        }

        [HttpPost]

        public void SendMail(SendMailDTO sendMailDto)
        {
            send.SendMail(sendMailDto);
            StatusCode(201, new { message = "sikeres kuldes" });
        }
    }
}
