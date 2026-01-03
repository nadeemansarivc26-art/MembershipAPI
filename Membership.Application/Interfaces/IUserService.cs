using Membership.Application.DTOs;
using Membership.Application.DTOs.Member;
using Membership.Domain.Entities;

namespace Membership.Application.Interfaces
{    
    public interface IUserService
    {
        Task<UserResponseDto> RegisterUserAsync(UserRequestDto userDto);
        Task<bool> VerifyUserAsync(string email,string verificationCode);
        Task<ForgotPasswordResponseDto> ForgotPassword(string email);
        Task<ResetPasswordResponseDto> ResetPassword(ResetPasswordRequestDto requestDto);
        Task<User?> UploadProfilePhotoAsync(UploadImageRequestDto requestDto);
        Task<ChangePasswordResponseDto> ChangePassword(ChangePasswordRequestDto requestDto);
    }
}
