namespace Intellicore_Tech.Services
{
    public interface IEmailService
    {
        Task SendJobApplicationAsync(
            string applicantName,
            string applicantEmail,
            string phoneNo,
            string coverLetter,
            IFormFile resumeFile);
    }
}