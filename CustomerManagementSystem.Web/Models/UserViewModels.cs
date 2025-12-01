
using System.ComponentModel.DataAnnotations;

namespace CustomerManagementSystem.Web.Models
{
   
        public class CreateModel
        {
        [Required]
        [EmailAddress]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Invalid email format.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter your name")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Please enter your lastname")]
        public string LastName { get; set; }

        [Required]
        [Phone]
        [RegularExpression(@"^\d+$", ErrorMessage = "Only numeric digits are allowed.")]
        [Display(Name = "Phone")]
        public string PhoneNumber { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }


        [Required(ErrorMessage = "You must accept the terms.")]
        [Display(Name = "Accept Terms")]
        public bool Terms { get; set; }
    }
    
}