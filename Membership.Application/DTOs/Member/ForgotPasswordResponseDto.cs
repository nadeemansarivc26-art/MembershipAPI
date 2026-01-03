namespace Membership.Application.DTOs.Member
{
   public class ForgotPasswordResponseDto
    {
        public string Email { get; set; }
        public string ActivationCode { get; set; }
        public string ReferenceUrl { get; set; }
        public string Message { get; set; }
        public ForgotPasswordResponseDto(string activationCode,string referenceUrl, string message, string email)
        {
            ActivationCode = activationCode;
            ReferenceUrl = referenceUrl;
            Message = message;
            Email = email;
        }
        public ForgotPasswordResponseDto()
        {
            
        }
    }
}
