using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Bookify.ViewModels
{
    public class EditProfileViewModel
    {
        // =========================================
        // COMMON
        // =========================================

        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Location { get; set; }

        public string? Description { get; set; }

        public string? ExistingImage { get; set; }

        // =========================================
        // IMAGE
        // =========================================

        public IFormFile? ProfileImage { get; set; }
    }
}