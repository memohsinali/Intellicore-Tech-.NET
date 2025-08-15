using Intellicore_Tech.Models;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace Intellicore_Tech.Services
{
    public class SmtpEmailService : IEmailService
    {
        private readonly SmtpSettings _smtp;
        private readonly ILogger<SmtpEmailService> _logger;

        public SmtpEmailService(IOptions<SmtpSettings> smtpOptions, ILogger<SmtpEmailService> logger)
        {
            _smtp = smtpOptions.Value;
            _logger = logger;
        }

        public async Task SendJobApplicationAsync(
            string applicantName,
            string applicantEmail,
            string phoneNo,
            string coverLetter,
            IFormFile resumeFile)
        {
            try
            {
                _logger.LogInformation("Sending job application email from {Email}", applicantEmail);

                // Validate SMTP settings
                if (string.IsNullOrEmpty(_smtp.Server) || string.IsNullOrEmpty(_smtp.Username) || string.IsNullOrEmpty(_smtp.Password))
                {
                    throw new InvalidOperationException("SMTP settings are not properly configured.");
                }

                using var client = new SmtpClient(_smtp.Server, _smtp.Port)
                {
                    Credentials = new NetworkCredential(_smtp.Username, _smtp.Password),
                    EnableSsl = _smtp.EnableSsl,
                    Timeout = 30000 // 30 second timeout
                };

                var subject = $"New Job Application: {applicantName}";
                var bodyHtml = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                        <h2 style='color: #333; border-bottom: 2px solid #007bff; padding-bottom: 10px;'>
                            New Job Application Received
                        </h2>
                        
                        <div style='background-color: #f8f9fa; padding: 20px; border-radius: 5px; margin: 20px 0;'>
                            <h3 style='color: #007bff; margin-top: 0;'>Applicant Information</h3>
                            <p><strong>Name:</strong> {System.Net.WebUtility.HtmlEncode(applicantName)}</p>
                            <p><strong>Email:</strong> <a href='mailto:{System.Net.WebUtility.HtmlEncode(applicantEmail)}'>{System.Net.WebUtility.HtmlEncode(applicantEmail)}</a></p>
                            <p><strong>Phone:</strong> {System.Net.WebUtility.HtmlEncode(phoneNo)}</p>
                        </div>
                        
                        <div style='margin: 20px 0;'>
                            <h3 style='color: #007bff;'>Cover Letter</h3>
                            <div style='background-color: #ffffff; border: 1px solid #dee2e6; padding: 15px; border-radius: 5px;'>
                                <pre style='white-space: pre-wrap; font-family: Arial, sans-serif; margin: 0;'>{System.Net.WebUtility.HtmlEncode(coverLetter)}</pre>
                            </div>
                        </div>
                        
                        <div style='margin-top: 30px; padding-top: 20px; border-top: 1px solid #dee2e6; color: #6c757d; font-size: 12px;'>
                            <p>This email was sent automatically from the job application system.</p>
                            <p>Application submitted on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>
                        </div>
                    </div>
                ";

                using var message = new MailMessage
                {
                    From = new MailAddress(_smtp.From, "Job Application System"),
                    Subject = subject,
                    Body = bodyHtml,
                    IsBodyHtml = true
                };

                // Set reply-to as applicant's email
                message.ReplyToList.Add(new MailAddress(applicantEmail, applicantName));

                // Send to HR inbox
                message.To.Add(_smtp.To);

                // Attach resume if present
                if (resumeFile != null && resumeFile.Length > 0)
                {
                    if (resumeFile.Length > 10 * 1024 * 1024)
                        throw new InvalidOperationException("File too large (max 10 MB).");

                    var allowedTypes = new[] { "application/pdf" };
                    if (!allowedTypes.Contains(resumeFile.ContentType?.ToLower()))
                        throw new InvalidOperationException("Only PDF files are allowed.");

                    var attachment = new Attachment(resumeFile.OpenReadStream(), resumeFile.FileName, resumeFile.ContentType);
                    message.Attachments.Add(attachment);
                }

                await client.SendMailAsync(message);
                _logger.LogInformation("Job application email sent successfully to {ToEmail}", _smtp.To);
            }
            catch (SmtpException ex)
            {
                _logger.LogError(ex, "SMTP error occurred while sending job application email");
                throw new InvalidOperationException($"Failed to send email: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while sending job application email");
                throw;
            }
        }
    }
}