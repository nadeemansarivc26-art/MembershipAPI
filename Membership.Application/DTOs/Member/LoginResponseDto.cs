namespace Membership.Application.DTOs.Member
{
    public class LoginResponseDto
    {
        public string AccessToken { get; init; }
        public string Email { get; init; }
        public string FullName { get; set; }

       //public DateTime ExpiresAt { get; set; }

        public LoginResponseDto(string token, string email, string fullName)
        {
            AccessToken = token;
            Email = email;
            FullName = fullName;
        }
    }
}
