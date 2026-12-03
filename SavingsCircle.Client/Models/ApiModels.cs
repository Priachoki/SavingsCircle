namespace SavingsCircle.Client.Models;

// Small copies of the API's DTOs - only the fields the client needs.
// Enums come from the API as text ("Monthly", "Collecting"), so they are strings here.

public class AuthResponse
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Token { get; set; } = "";
}

public class GroupSummary
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal ContributionAmount { get; set; }
    public string Currency { get; set; } = "EUR";
    public string Frequency { get; set; } = "";
    public string Status { get; set; } = "";
}

public class GroupDetail : GroupSummary
{
    public List<GroupMember> Members { get; set; } = new();
}

public class GroupMember
{
    public int MembershipId { get; set; }
    public string FullName { get; set; } = "";
    public string Role { get; set; } = "";
}

public class RoundStatus
{
    public int Id { get; set; }
    public int RoundNumber { get; set; }
    public string RecipientName { get; set; } = "";
    public DateOnly DueDate { get; set; }
    public string State { get; set; } = "";
    public List<PaymentStatus> Members { get; set; } = new();
}

public class PaymentStatus
{
    public int MembershipId { get; set; }
    public string FullName { get; set; } = "";
    public bool HasPaid { get; set; }
}

public class PayoutResult
{
    public int RoundNumber { get; set; }
    public string RecipientName { get; set; } = "";
    public decimal AmountPaidOut { get; set; }
    public string GroupStatus { get; set; } = "";
    public int? NextRoundNumber { get; set; }
    public string? NextRecipientName { get; set; }
}

public class InvitationPreview
{
    public string GroupName { get; set; } = "";
    public decimal ContributionAmount { get; set; }
    public string Currency { get; set; } = "EUR";
    public string Frequency { get; set; } = "";
    public DateOnly StartDate { get; set; }
    public bool IsPersonal { get; set; }
    public bool IsValid { get; set; }
}

public class JoinResult
{
    public int GroupId { get; set; }
    public string GroupName { get; set; } = "";
}