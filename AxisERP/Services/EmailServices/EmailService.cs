using System.Net.Mail;
using System.Net;

namespace AxisERP.Services.EmailServices
{
    public class EmailService
    {
        public async Task<bool> SendEmailAsync(string to, string subject, string htmlContent)
        {
            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("shahidpvt80@gmail.com", "wvzt dgpk woez kqxt"),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress("shahidpvt80@gmail.com"),
                Subject = subject,
                Body = htmlContent,
                IsBodyHtml = true,
            };

            mailMessage.To.Add(to);

            smtpClient.SendMailAsync(mailMessage);


            return true;
        }

    }
}
