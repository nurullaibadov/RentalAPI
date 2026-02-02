using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rental.Application.Interfaces.Services
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string to, string subject, string body, bool isHtml = true);
        Task<bool> SendReservationConfirmationAsync(string email, string reservationNumber);
        Task<bool> SendWelcomeEmailAsync(string email, string name);
        Task<bool> SendPasswordResetEmailAsync(string email, string resetLink);
    }
}
