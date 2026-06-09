using System.ComponentModel.DataAnnotations;

namespace Nazrinexam.ViewModels
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Password reqiured")]
        [StringLength(30, ErrorMessage = " is lomg")]
        [MinLength(2, ErrorMessage = "password short")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Email reqiured")]
        public string Email { get; set; }
    }
}
