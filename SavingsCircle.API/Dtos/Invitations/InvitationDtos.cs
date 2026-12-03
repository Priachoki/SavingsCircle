using System.ComponentModel.DataAnnotations;
using SavingsCircle.API.Entities.Enums;

namespace SavingsCircle.API.DTOs.Invitations;

// What the treasurer sends when making an invite
public class CreateInvitationRequest
{
    // Leave empty for a shared link, or fill in to invite one specific person
    [EmailAddress]
    public string? Email { get; set; }

    // How many days the invite works for (default one week)
    [Range(1, 30)]
    public int ExpiresInDays { get; set; } = 7;

    // Only for shared links - personal invites are always single use
    [Range(1, 50)]
    public int? MaxUses { get; set; }
}

// What the treasurer sees about an invite
public record InvitationDto(
    int Id,
    int GroupId,
    string Token,
    string? InvitedEmail,
    DateTime ExpiresAt,
    int? MaxUses,
    int TimesUsed,
    bool IsRevoked,
    bool IsValid);

// What anyone sees when they open the link (no private details)
public record InvitationPreviewDto(
    string GroupName,
    decimal ContributionAmount,
    string Currency,
    GroupFrequency Frequency,
    DateOnly StartDate,
    bool IsPersonal,
    bool IsValid);

// An invite waiting in my "inbox"
public record MyInvitationDto(
    string Token,
    int GroupId,
    string GroupName,
    decimal ContributionAmount,
    string Currency,
    GroupFrequency Frequency,
    DateTime ExpiresAt);

// What the person joining gets back
public record JoinResultDto(
    int GroupId,
    string GroupName,
    int MembershipId,
    MemberRole Role);