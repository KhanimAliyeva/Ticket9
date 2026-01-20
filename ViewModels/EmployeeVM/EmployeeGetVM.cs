using Ticket9.Models;

namespace Ticket9.ViewModels.EmployeeVM
{
    public class EmployeeGetVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
    }
}
