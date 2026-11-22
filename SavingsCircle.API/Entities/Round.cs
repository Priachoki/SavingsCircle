namespace SavingsCircle.API.Entities.Enums;

public class Round
{
    
    public int Id { get; set; }
    public int GroupId { get; set; }
    public SavingsGroup Group { get; set; } = null!;
    public int RoundNumber { get; set; }

    public int RecipientMembershipId { get; set; }
    public Membership RecipientMembership { get; set; } = null!;    

    public DateOnly DueDate { get; set; }
    public RoundState State { get; set; } = RoundState.Collecting;
    public DateTime? PaidOutAt { get; set; }
    public ICollection<Contribution> Contributions { get; set; } = new List<Contribution>();
    
}
