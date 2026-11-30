using System.ComponentModel.DataAnnotations;

namespace SavingsCircle.API.Dtos.Groups
{
    //memebership ids in the order members will receive the pot
    public class PayoutOrderRequest
    {
        [Required, MinLength(2)]
        public List<int> MembershipIds { get; set; } = new();
    }
}
