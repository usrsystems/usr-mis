
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using MimeKit;
using MimeKit.Text;
using USR.ViewModels.Emails;

namespace USR.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync<T>(EmailViewModel<T> emailViewModel);
        Task SendEmailAsync(List<string> toAddresses, string subject, string htmlMessage);
        Task SendEmailAsync(string toAddress, string subject, string htmlMessage);

        Task SendEmailWithImageAsync<T>(EmailViewModel<T> emailViewModel);
        
    }

    public class EmailService : IEmailService
    {
        private readonly string _host;
        private readonly string _from;
        private readonly IConfiguration _configuration;
        private readonly int _port;
        private readonly string _username;
        private readonly string _password;
        private readonly bool _isHtml;
        private readonly bool _enableSSL;
        private readonly bool _enableEmails;
        private readonly string _path;
        private readonly IRazorViewRenderer _viewRender;
        private readonly ApplicationDbContext _context;

        public EmailService(IConfiguration configuration,  IRazorViewRenderer viewRender, ApplicationDbContext context)
        {
            _viewRender = viewRender;
            _configuration = configuration;
            _context = context;
            _from = _configuration["EmailSender:From"];
            _host = _configuration["EmailSender:Host"];
            _port = _configuration.GetValue<int>("EmailSender:Port", 25);
            _password = _configuration["EmailSender:Password"];
            _username = _configuration["EmailSender:Username"];
            _isHtml = _configuration.GetValue<bool>("EmailSender:IsBodyHtml", false);
            _enableSSL = _configuration.GetValue<bool>("EmailSender:EnableSSL", false);
            _path = _configuration["EmailSender:FileFolder"] ?? "";
            _enableEmails = _configuration.GetValue<bool>("EmailSender:EnableEmails", false);
            if (string.IsNullOrEmpty(_path))
            {
                this._path = "~/Views/Emails/";
            }
        }

        public async Task<string> CreateMailMessageAsync<T>(T model)
        {
            var emailMessage = "";
            var path = $"{_path}{typeof(T).Name}.cshtml".Replace("Email.cshtml", ".cshtml");
            try
            {
                emailMessage = await _viewRender.RenderViewToStringAsync(path, model);
            }
            catch (Exception e)
            {
                ElmahExtensions.RaiseError(e);
            }
            return emailMessage;
        }

        public async Task SendEmailAsync<T>(EmailViewModel<T> emailViewModel)
        {
            try
            {
                string body = await CreateMailMessageAsync(emailViewModel.Email);
                MimeMessage message = new MimeMessage();
                message.From.Add(MailboxAddress.Parse(_username));
                message.To.Add(!_enableEmails ? MailboxAddress.Parse(_configuration["EmailSender:UserName"]) : MailboxAddress.Parse(emailViewModel.To));
                message.Subject = emailViewModel.Subject;
                TextFormat textFormat = emailViewModel.IsHtml ? TextFormat.Html : TextFormat.Plain;
                message.Body = new TextPart(textFormat)
                {
                    Text = body
                };
                using SmtpClient client = new SmtpClient();
                // Accept all SSL certificates (in case the server supports STARTTLS)
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                await client.ConnectAsync(_host, _port, false);
                // Note: since we don't have an OAuth2 token, disable
                // the XOAUTH2 authentication mechanism.
                client.AuthenticationMechanisms.Remove("XOAUTH2");
                // Note: only needed if the SMTP server requires authentication
                await client.AuthenticateAsync(_username, _password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception e)
            {
                ElmahExtensions.RaiseError(e);
            }
        }
        public async Task SendEmailWithImageAsync<T>(EmailViewModel<T> emailViewModel)
        {
            try
            {
              

                string htmlBody = await CreateMailMessageAsync(emailViewModel.Email);

                var message = new MimeMessage();
                message.From.Add(MailboxAddress.Parse(_username));
                message.To.Add(!_enableEmails
                    ? MailboxAddress.Parse(_configuration["EmailSender:UserName"])
                    : MailboxAddress.Parse(emailViewModel.To));
                message.Subject = emailViewModel.Subject;

                var builder = new BodyBuilder
                {
                    HtmlBody = htmlBody
                };

                // Attach QR Code if available
                if (emailViewModel.QRCode != null)
                {
                    var image = builder.LinkedResources.Add("qrcode.png", emailViewModel.QRCode);
                    image.ContentId = "image-code";
                    image.ContentDisposition = new ContentDisposition(ContentDisposition.Inline);
                }

                message.Body = builder.ToMessageBody();

                using var client = new SmtpClient();
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                await client.ConnectAsync(_host, _port, false);
                client.AuthenticationMechanisms.Remove("XOAUTH2");
                await client.AuthenticateAsync(_username, _password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception e)
            {
                ElmahExtensions.RaiseError(e);
            }
        }


        public async Task SendEmailAsync(string toAddress, string subject, string htmlMessage)
        {
            try
            {

                var message = new MimeMessage();
                message.From.Add(MailboxAddress.Parse(_username));
                message.To.Add(!_enableEmails ? MailboxAddress.Parse(_configuration["EmailSender:UserName"]) : MailboxAddress.Parse(toAddress));
                message.Subject = subject;
                var textFormat = string.IsNullOrWhiteSpace(htmlMessage) ? TextFormat.Html : TextFormat.Plain;
                message.Body = new TextPart(textFormat)
                {
                    Text = htmlMessage
                };

                using var client = new SmtpClient();
                // Accept all SSL certificates (in case the server supports STARTTLS)
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                await client.ConnectAsync(_host, _port, false);

                // Note: since we don't have an OAuth2 token, disable
                // the XOAUTH2 authentication mechanism.
                client.AuthenticationMechanisms.Remove("XOAUTH2");
                // Note: only needed if the SMTP server requires authentication
                await client.AuthenticateAsync(_username, _password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception e)
            {
                ElmahExtensions.RaiseError(e);
            }

        }

        public async Task SendEmailAsync(List<string> toAddresses, string subject, string htmlMessage)
        {
            try
            {

                var message = new MimeMessage();
                message.From.Add(MailboxAddress.Parse(_username));
                if (!_enableEmails)
                {
                    message.To.Add(MailboxAddress.Parse("okorir@developmentpathways.co.uk"));
                }
                else
                    message.To.AddRange(toAddresses.Select(x => MailboxAddress.Parse(x)));

                message.Subject = subject;
                var textFormat = string.IsNullOrWhiteSpace(htmlMessage) ? TextFormat.Html : TextFormat.Plain;
                message.Body = new TextPart(textFormat)
                {
                    Text = htmlMessage
                };

                using var client = new SmtpClient();
                // Accept all SSL certificates (in case the server supports STARTTLS)
                client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                await client.ConnectAsync(_host, _port, false);

                // Note: since we don't have an OAuth2 token, disable
                // the XOAUTH2 authentication mechanism.
                client.AuthenticationMechanisms.Remove("XOAUTH2");
                // Note: only needed if the SMTP server requires authentication
                await client.AuthenticateAsync(_username, _password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception e)
            {
                ElmahExtensions.RaiseError(e);
            }

        }

    }
}

