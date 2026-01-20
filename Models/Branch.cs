using Ticket9.Models.Common;

namespace Ticket9.Models
{
    public class Branch:BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public ICollection<Employee> Employees { get; set; } = [];
    }
}
