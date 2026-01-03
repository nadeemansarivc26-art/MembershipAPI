namespace Membership.Application.DTOs.Member
{
    public class UserRequestDto(string email, string passwordHash,
        string firstName, string middleName, string lastName, string phoneNumber, string gender)
    {
        public string Email { get; set; } = email;
        public string PasswordHash { get; set; } = passwordHash;
        public string FirstName { get; set; } = firstName;
        public string MiddleName { get; set; } = middleName;
        public string LastName { get; set; } = lastName;
        public DateTime DOB { get; set; }
        public string Gender { get; set; } = gender;
        public string PhoneNumber { get; set; } = phoneNumber;
    }
}
