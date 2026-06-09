using Nazrinexam.Models.Base;

namespace Nazrinexam.Models
{
    public class Employee:BaseEntity
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public Position Position { get; set; }
        public int PositionId { get; set; }
    }
}
