using System.ComponentModel.DataAnnotations;

namespace SavingsCircle.API.Dtos.Groups
{
    public class AddMemberRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
