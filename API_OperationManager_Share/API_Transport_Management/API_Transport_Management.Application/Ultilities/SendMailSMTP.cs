using API_Transport_Management.Models.Response;
using API_Transport_Management.Utilities;
using API_Transport_Management.Data.Entities;
using Microsoft.Extensions.Configuration;
using System.Net.Mail;

namespace API_Transport_Management.Application.Ultilities
{
    public interface ISendMailSMTP
    {
        Task<int> SendMail(string toMail, string subject, string message);
        Task<int> SendMailBySupplierConfig(SupplierConfig config, string toMail, string subject, string message);
    }
    public class SendMailSMTP : ISendMailSMTP
    {
        private readonly IConfiguration _config;

        public SendMailSMTP(IConfiguration config)
        {
            _config = config;
        }

        public async Task<int> SendMail(string toMail, string subject, string message)
        {
            try
            {
                var portText = _config["MailSMPTConfig:port"];
                var port = string.IsNullOrWhiteSpace(portText) ? 587 : int.TryParse(portText, out var configuredPort) ? configuredPort : 0;
                return await SendUsingSettings(_config["MailSMPTConfig:host"], port,
                    _config["MailSMPTConfig:fromEmail"], _config["MailSMPTConfig:displayName"],
                    _config["MailSMPTConfig:password"], toMail ?? _config["MailSMPTConfig:toEmail"], subject, message);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public async Task<int> SendMailBySupplierConfig(SupplierConfig config, string toMail, string subject, string message)
        {
            try
            {
                if (config == null || config.Status != 1 || string.IsNullOrWhiteSpace(config.MailPassword))
                    return 0;
                return await SendUsingSettings(config.MailHost, config.MailPort ?? 587,
                    config.MailFrom, config.MailDisplayName, Encryptor.Decrypt(config.MailPassword),
                    toMail ?? config.MailTo, subject, message);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        private static async Task<int> SendUsingSettings(string host, int port, string fromEmail,
            string displayName, string password, string toMail, string subject, string message)
        {
            if (string.IsNullOrWhiteSpace(host) || port < 1 || port > 65535 ||
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(toMail) ||
                string.IsNullOrWhiteSpace(subject) || message == null ||
                subject.Contains('\r') || subject.Contains('\n') || !MailAddress.TryCreate(fromEmail, out var sender))
                return 0;

            using var mail = new MailMessage
            {
                From = new MailAddress(sender.Address, displayName ?? string.Empty),
                IsBodyHtml = true,
                Subject = subject,
                Body = message
            };
            var addresses = toMail.Split([';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase);
            foreach (var address in addresses)
            {
                if (!MailAddress.TryCreate(address, out var recipient))
                    return 0;
                mail.To.Add(recipient);
            }
            if (mail.To.Count == 0)
                return 0;

            using var smtpClient = new SmtpClient(host.Trim(), port)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new System.Net.NetworkCredential(sender.Address, password),
                DeliveryMethod = SmtpDeliveryMethod.Network
            };
            await smtpClient.SendMailAsync(mail);
            return 1;
        }
    }
}
