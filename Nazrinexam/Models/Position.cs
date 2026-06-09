using Nazrinexam.Models.Base;

namespace Nazrinexam.Models
{
    public class Position:BaseEntity
    {
        public string Name { get; set; }
        public List<Employee> Employees { get; set; }

    }
}
