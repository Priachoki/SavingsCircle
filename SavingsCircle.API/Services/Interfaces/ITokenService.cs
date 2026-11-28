
using SavingsCircle.API.Entities;
using SavingsCircle.API.Dtos.Auth;

namespace SavingsCircle.API.Services.Interfaces
{
    public interface ITokenService
    {
        AuthResponse CreateToken(User user);
    }
}
