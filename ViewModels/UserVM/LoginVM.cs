using System.ComponentModel.DataAnnotations;

namespace Ticket9.ViewModels.UserVM
{
    public class LoginVM
    {
        [Required,EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required,DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool IsRemember { get; set; }
    }
}
