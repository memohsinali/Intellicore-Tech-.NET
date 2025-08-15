using Intellicore_Tech.Models;
using Intellicore_Tech.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;

namespace Intellicore_Tech.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationsController : ControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly ILogger<ApplicationsController> _logger;

        public ApplicationsController(IEmailService emailService, ILogger<ApplicationsController> logger)
        {
            _emailService = emailService;
            _logger = logger;
        }

        [HttpPost]
        [RequestSizeLimit(10 * 1024 * 1024)] // 10MB limit
        public async Task<IActionResult> SubmitApplication([FromForm] ApplicationFormModel model)
        {
            try
            {
                _logger.LogInformation("Received application submission for: {Name} ({Email})",
                    model?.Name, model?.Email);

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    _logger.LogWarning("Model validation failed: {Errors}", string.Join(", ", errors));
                    return BadRequest(new { message = "Validation failed", errors });
                }

                // Validate file
                if (model.Resume == null || model.Resume.Length == 0)
                {
                    return BadRequest(new { message = "Resume file is required." });
                }

                if (model.Resume.Length > 10 * 1024 * 1024)
                {
                    return BadRequest(new { message = "File size must be less than 10 MB." });
                }

                var allowedTypes = new[] { "application/pdf" };
                if (!allowedTypes.Contains(model.Resume.ContentType?.ToLower()))
                {
                    return BadRequest(new { message = "Only PDF files are allowed." });
                }

                await _emailService.SendJobApplicationAsync(
                    model.Name,
                    model.Email,
                    model.PhoneNo,
                    model.CoverLetter,
                    model.Resume);

                _logger.LogInformation("Application submitted successfully for: {Name}", model.Name);
                return Ok(new { message = "Application submitted and emailed successfully." });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Invalid operation during application submission");
                return BadRequest(new { message = ex.Message });
            }
            catch (SmtpException ex)
            {
                _logger.LogError(ex, "SMTP error during application submission");
                return StatusCode(500, new
                {
                    message = "Email service error. Please try again later.",
                    details = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during application submission");
                return StatusCode(500, new
                {
                    message = "Internal server error. Please try again later.",
                    details = ex.Message
                });
            }
        }

        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok(new { message = "Applications controller is working!", timestamp = DateTime.Now });
        }
    }
}