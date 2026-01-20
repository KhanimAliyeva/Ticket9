using Ticket9.Models.Common;

namespace Ticket9.Models
{
    public class Employee : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public Branch? Branch { get; set; } 
        public int BranchId { get; set; }
    }
}
