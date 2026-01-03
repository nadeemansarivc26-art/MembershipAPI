using Membership.Application.DTOs.Member;
using Membership.Application.Interfaces;
using Membership.Domain.Interfaces;
using Membership.Infrastructure.Security;

namespace Membership.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly ILoginRepository _userRepository;
        private readonly JwtTokenGenerator _jwt;

        public AuthService(ILoginRepository userRepository, JwtTokenGenerator jwt)
        {
            _userRepository = userRepository;
            _jwt = jwt;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
        {            
            var user = await _userRepository.GetByEmailAsync(request.Email);
            //string hashedPassword = PasswordHasher.Hash(request.Password);
            //string guid = Guid.NewGuid().ToString();

            if (user is null || !PasswordHasher.Verify(request.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid email or password");
            

            // Example: return fake token (replace with JWT)
            //var token = Guid.NewGuid().ToString();

            var token = _jwt.GenerateToken(user.Id, user.Email);
            string fullName = string.Join(" ", new[] { user.FirstName, user.MiddleName, user.LastName }
                .Where(s => !string.IsNullOrWhiteSpace(s)));

            return new LoginResponseDto(token, user.Email, fullName);
        }
    }
}
