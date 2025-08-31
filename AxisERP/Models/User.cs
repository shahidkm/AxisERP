using System;
using System.ComponentModel.DataAnnotations;

namespace AxisERP.Models
{
    public class User
    {
        [Key]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "Fullname is required")]
        [StringLength(100, ErrorMessage = "Fullname can't be longer than 100 characters")]
        public string Fullname { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters")]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } = "User";
        public string? ForgetPasswordOtp {  get; set; }
        public DateTime? ForgetPasswordOtpCreatedDate { get; set; }

        public DateTime CreateAt { get; set; } = DateTime.Now;
    }
}
