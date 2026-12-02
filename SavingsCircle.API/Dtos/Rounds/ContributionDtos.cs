using System.ComponentModel.DataAnnotations;
using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.Dtos.Rounds
{
    
    public class RecordContributionRequest
    {
        [Required]
        public int? MembershipId { get; set; }

        [Range(typeof(decimal), "0.01", "100000")]
        public decimal Amount { get; set; }
    }

 
    public class UpdateContributionRequest
    {
        [Required]
        public int? MembershipId { get; set; }

        [Required]
        public DateTime? PaidAt { get; set; }
    }

  
    public record ContributionDto(int Id, int RoundId, int RoundNumber, int MembershipId,
        string MemberName, decimal Amount, DateTime PaidAt, RoundState RoundState);
}