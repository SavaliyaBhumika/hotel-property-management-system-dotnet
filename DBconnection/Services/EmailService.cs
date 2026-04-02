using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;


namespace DBconnection.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<bool> SendEmailAsync(string email, string subject, string content, string[] cc,string userName = null,string password = null,string host = null,string port = null,byte[] attachment = null,string attachmentName = null)
        {
            // Initialization.  
            bool isSend = false;

            try
            {
                using (var client = new SmtpClient())
                {
                    var credential = new NetworkCredential
                    {
                        UserName = (userName == null?_configuration["Email:Email"]: userName),
                        Password = (password == null ? _configuration["Email:Password"] : password)
                    };

                    client.Host = (host == null? _configuration["Email:Host"] : host);
                    client.Port = int.Parse((port == null ? _configuration["Email:Port"] : port));
                    client.EnableSsl = true;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = false;
                    client.Credentials = credential;

                    using (var emailMessage = new MailMessage())
                    {
                        foreach (var emailAddress in email.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            emailMessage.To.Add(emailAddress);
                        }

                        emailMessage.From = new MailAddress(_configuration["Email:Email"]);

                        if (cc != null && cc.Length > 0)
                        {
                            foreach (var ccEmail in cc)
                            {
                                emailMessage.CC.Add(new MailAddress(ccEmail));
                            }
                        }

                        emailMessage.Subject = subject;
                        emailMessage.Body = content;
                        emailMessage.Priority = MailPriority.High;

                        emailMessage.BodyEncoding = System.Text.Encoding.UTF8;

                        emailMessage.IsBodyHtml = true;

                        if (attachment != null && attachment.Length > 0) {
                            Attachment pdfAttachment = new Attachment(new MemoryStream(attachment), string.IsNullOrEmpty(attachmentName) ? "Invoice.pdf" : attachmentName);
                            pdfAttachment.ContentType.MediaType = System.Net.Mime.MediaTypeNames.Application.Pdf;
                            emailMessage.Attachments.Add(pdfAttachment);
                        }

                        //Add this line to bypass the certificate validation
                        System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate (object s,
                        System.Security.Cryptography.X509Certificates.X509Certificate certificate,
                        System.Security.Cryptography.X509Certificates.X509Chain chain,
                        System.Net.Security.SslPolicyErrors sslPolicyErrors)
                        {
                            return true;
                        };

                        await client.SendMailAsync(emailMessage);

                        isSend = true;
                    }
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return isSend;

        }

    }
}
