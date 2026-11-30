using System.ComponentModel.DataAnnotations;
using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Dtos.Groups
{
    
    public class GroupRequest
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(typeof(decimal), "1", "100000")]
        public decimal ContributionAmount { get; set; }

        [Required, StringLength(3, MinimumLength = 3)]
        public string Currency { get; set; } = "EUR";

        
        [Required]
        public GroupFrequency? Frequency { get; set; }

        [Required]
        public DateOnly? StartDate { get; set; }
    }
}