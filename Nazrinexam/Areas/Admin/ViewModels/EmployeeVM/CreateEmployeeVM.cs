using System.ComponentModel.DataAnnotations;
using Nazrinexam.Models;

namespace Nazrinexam.Areas.Admin.ViewModels.EmployeeVM
{
    public class CreateEmployeeVM
    {
        [Required(ErrorMessage = "Name ise reqiured")]
        [StringLength(30, ErrorMessage = "Name is lomg")]
        [MinLength(2, ErrorMessage = "Name short")]
        public string Name { get; set; }


        [Required(ErrorMessage = "Surname ise reqiured")]
        [StringLength(30, ErrorMessage = "Surname is lomg")]
        [MinLength(2, ErrorMessage = "Surname short")]
        public string Surname { get; set; }


        [Required(ErrorMessage = "Description ise reqiured")]
        [StringLength(30, ErrorMessage = "Description is lomg")]
        [MinLength(2, ErrorMessage = "Description short")]
        public string Description { get; set; }

        [Required(ErrorMessage = " reqiured")]
       
        public string ImageUrl { get; set; }

        public IFormFile ImageFile { get; set; }

        [Required(ErrorMessage = " reqiured")]
       
        public int PositionId { get; set; }
        public Position Position { get; set; }
    }
}
