
using System.ComponentModel.DataAnnotations;

namespace CustomerManagement.Domain.Entities
{
    public class Customer
    {
        private string name;
        private string lastname;
        private string email;
        private string phoneNumber;


        public int CustomerID { get; set; }

        [Required(ErrorMessage = "Please enter your name!")]
        public string FirstName
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }

        [Required(ErrorMessage = "Please enter your lastname!")]
        public string LastName
        {
            get
            {
                return lastname;
            }
            set
            {
                lastname = value;
            }
        }

        [Required]
        [EmailAddress]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Invalid email format!")]
        [Display(Name = "Email")]
        public string Email
        {
            get
            {
                return email;
            }
            set
            {
                email = value;
            }
        }

        [Required]
        [Phone]
        [RegularExpression(@"^\d+$", ErrorMessage = "Only numeric digits are allowed!")]
        [Display(Name = "Phone")]
        public string PhoneNumber
        {
            get
            {
                return phoneNumber;
            }
            set
            {
                phoneNumber = value;
            }
        }

       /* [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long!", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match!")]
        public string ConfirmPassword { get; set; }
       */
    }

}
