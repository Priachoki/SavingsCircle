using Microsoft.AspNetCore.Identity;
using SavingsCircle.API.Dtos.Auth;
using SavingsCircle.API.Entities;
using SavingsCircle.API.Exceptions;
using SavingsCircle.API.Repositories.Interfaces;
using SavingsCircle.API.Services.Interfaces;

namespace SavingsCircle.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;
        private readonly ITokenService _tokens;
        private readonly IPasswordHasher<User> _hasher;

        public AuthService(IUserRepository users, ITokenService tokens, IPasswordHasher<User> hasher)
        {
            _users = users;
            _tokens = tokens;
            _hasher = hasher;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            string email = NormaliseEmail(request.Email);
            if (await _users.EmailExistsAsync(email))
            {
                throw new ConflictException("An account with this email already exists.");
            }

            var user = new User
            {
                FullName = request.FullName.Trim(),
                Email = email,
                PhoneNumber = request.PhoneNumber?.Trim()
            };

            //Save only the hash password not the real one
            user.PasswordHash = _hasher.HashPassword(user, request.Password);

            await _users.AddAsync(user);
            await _users.SaveChangesAsync();

            return _tokens.CreateToken(user);
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _users.GetByEmailAsync(NormaliseEmail(request.Email));

            //Same message for both wrong email and password
            if(user == null)
            {
                throw new UnauthorizedAccessException("Incorrect email or password.");
            }

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException("Incorrect email or password.");
            }

            return _tokens.CreateToken(user);
        }

        // Amina@Example.com and amina@example.com should be the same account
        private static string NormaliseEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }
    }
}
