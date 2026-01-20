using System.ComponentModel.DataAnnotations;

namespace Ticket9.ViewModels.EmployeeVM
{
    public class EmployeeUpdateVM
    {
        [Required]
        public int Id { get; set; }

        [Required, MaxLength(256)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(256)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public IFormFile? ImageFile { get; set; }

        [Required]
        public int BranchId { get; set; }
    }
}
