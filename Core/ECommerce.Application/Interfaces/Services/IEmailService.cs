using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Interfaces.Services
{
    public interface IEmailService
    {
        Task SendEmail(string to, string subject, string body);
    }
}
