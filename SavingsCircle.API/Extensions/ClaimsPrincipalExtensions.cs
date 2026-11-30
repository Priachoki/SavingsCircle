using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using SavingsCircle.API.Exceptions;

namespace SavingsCircle.API.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
       
        public static int GetUserId(this ClaimsPrincipal user)
        {
            string? id = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

            if (!int.TryParse(id, out int userId))
            {
                throw new UnauthorizedException("You need to log in.");
            }

            return userId;
        }
    }
}