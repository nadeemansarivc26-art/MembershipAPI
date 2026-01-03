namespace Membership.Application.DTOs.Member
{
    public class ResetPasswordRequestDto
    {
        public string Email { get; set; }
        public string ActivationCode { get; set; }
        public string Password { get; set; }
        public ResetPasswordRequestDto()
        {
            
        }
        public ResetPasswordRequestDto(string email,string activationCode, string password)
        {
            Email = email;
            ActivationCode = activationCode;
            Password = password;
            
        }
    }
}
