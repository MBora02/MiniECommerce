using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace MiniECommerce.ViewModels
{
    public class ProfileEditViewModel
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Invalid phone number format.")]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [StringLength(250, ErrorMessage = "Address cannot exceed 250 characters.")]
        public string? Address { get; set; }

        [Display(Name = "Profile Picture")]
        public IFormFile? ImageFile { get; set; }

        public string? ImageUrl { get; set; }
    }
}
