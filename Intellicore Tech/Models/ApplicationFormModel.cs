using System.ComponentModel.DataAnnotations;

namespace Intellicore_Tech.Models
{
    public class ApplicationFormModel
    {
        [Required(ErrorMessage = "Name is required")]
        [MaxLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [MaxLength(200, ErrorMessage = "Email cannot exceed 200 characters")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [MaxLength(30, ErrorMessage = "Phone number cannot exceed 30 characters")]
        public string PhoneNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Cover letter is required")]
        [MaxLength(4000, ErrorMessage = "Cover letter cannot exceed 4000 characters")]
        public string CoverLetter { get; set; } = string.Empty;

        [Required(ErrorMessage = "Resume file is required")]
        public IFormFile Resume { get; set; }

        // Optional: JobId if you want to track which job they applied for
        public int? JobId { get; set; }
    }
}