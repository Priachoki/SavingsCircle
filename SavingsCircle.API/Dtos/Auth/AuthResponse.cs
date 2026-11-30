namespace SavingsCircle.API.Dtos.Auth
{
    public record AuthResponse(int UserId, string FullName, string Email, string Token, DateTime ExpiresAt);
}