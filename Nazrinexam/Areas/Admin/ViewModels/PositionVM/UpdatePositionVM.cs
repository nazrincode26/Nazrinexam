using System.ComponentModel.DataAnnotations;

namespace Nazrinexam.Areas.Admin.ViewModels.PositionVM
{
    public class UpdatePositionVM
    {

        [Required(ErrorMessage = "Name ise reqiured")]
        [StringLength(30, ErrorMessage = "Name is lomg")]
        [MinLength(2, ErrorMessage = "Name short")]
        public string Name { get; set; }
        [Required(ErrorMessage = "reqiured")]
        public int Id { get; set; }
    }
}
