using Membership.Domain.Interfaces;

namespace Membership.Domain.Entities
{
    public class User:BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string Email { get; set; }
        public DateTime? DOB { get; set; }
        public string? Gender { get; set; }
        public string? PhoneNumber { get; set; }
        public string PasswordHash { get; set; } = default!;
        public string? ProfilePicName { get; set; }
        public string? FilePath { get; set; }
        public bool IsActive { get; set; } = true;               
        public string? VerificationCode { get; set; }
        public string? ActivationCode { get; set; }
        //public bool IsVerified { get; set; } = false;
        public bool? IsVerified { get; set; }
        public DateTime? LastPasswordDate  { get; set; }
    }
}
