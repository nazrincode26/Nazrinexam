using System.ComponentModel.DataAnnotations;

namespace Nazrinexam.ViewModels
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Name ise reqiured")]
        [StringLength(30, ErrorMessage = "Name is lomg")]
        [MinLength(2, ErrorMessage = "Name short")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Surname ise reqiured")]
        [StringLength(30, ErrorMessage = "Surname is lomg")]
        [MinLength(2, ErrorMessage = "Surname short")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Name ise reqiured")]
        [StringLength(30, ErrorMessage = "Name is lomg")]
        [MinLength(2, ErrorMessage = "Name short")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password reqiured")]
        [StringLength(30, ErrorMessage = " is lomg")]
        [MinLength(2, ErrorMessage = "password short")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Email reqiured")]
        public string Email { get; set; }
    }
}
