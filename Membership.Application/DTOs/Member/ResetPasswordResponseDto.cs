namespace Membership.Application.DTOs.Member
{
    public class ResetPasswordResponseDto
    {
        public string Message { get; set; }
        public string Email { get; set; }
        public ResetPasswordResponseDto()
        {
            
        }
        public ResetPasswordResponseDto(string message, string email)
        {
            Email = email;
            Message = message;
            
        }       
    }
}
