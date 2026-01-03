namespace Membership.Application.DTOs.Member
{
    public class LoginRequestDto
    {
        public string Email { get; }
        public string Password { get; }

        public LoginRequestDto(string email, string password)
        {
            Email = email;
            Password = password;
        }

        public override bool Equals(object? obj)
        {
            return obj is LoginRequestDto other &&
                   Email == other.Email &&
                   Password == other.Password;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Email, Password);
        }
    }
}
