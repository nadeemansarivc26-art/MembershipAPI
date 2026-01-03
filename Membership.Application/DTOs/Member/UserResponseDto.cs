namespace Membership.Application.DTOs.Member
{
    public class UserResponseDto
    {
        public string Email { get; set; } 
        public string FirstName { get; set; } 
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Message { get; set; }
        public string VerificationCode { get; set; }
        public UserResponseDto(string email, string firstName, string middleName, string lastName, string message, string vCode)
        {
            Email = email;
            FirstName = firstName;
            MiddleName = middleName;
            LastName = lastName;
            Message = message;
            VerificationCode = vCode;
            
        }

        public UserResponseDto()
        {
        }
    }
}
