using System.Threading.Tasks;

namespace DBconnection.Services
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string email, string subject, string content, string[] cc,string userName = null, string password = null, string host = null, string port = null, byte[] attachment = null,string attachmentName = null);
    }
}
