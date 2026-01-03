using Azure.Core;
using Membership.Application.DTOs;
using Membership.Application.DTOs.Member;
using Membership.Application.Interfaces;
using Membership.Domain.Entities;
using Membership.Domain.Interfaces;
using Membership.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace Membership.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
      
        private readonly JwtTokenGenerator _jwtToken;

        public UserService(IUserRepository signupRepository, JwtTokenGenerator jwtToken)
        {
            _userRepository = signupRepository;
           
            _jwtToken = jwtToken;
        }

        public async Task<ForgotPasswordResponseDto> ForgotPassword(string email)
        {
            var response = new ForgotPasswordResponseDto();
            try
            {
                var user = await _userRepository.GetByEmailAsync(email);
                if (user == null) return null;
                var activationCode = RandomNumberGenerator.GetInt32(100000, 999999); // Random 6 digit code
                if (user.IsActive && user.IsVerified == true)
                {
                    user.ActivationCode = activationCode.ToString();
                    await _userRepository.UpdateUserAsync(user);

                    //await _userRepository.UpdateEntityFieldsAsync(
                    //    user.Email,
                    //    new Dictionary<string, object>
                    //    {
                    //        { "ActivationCode", user.ActivationCode }

                    //    });

                    response.ReferenceUrl = $"https://yourapp.com/resetpassword/{user.Email}/{activationCode}"; //domain name will change
                                                                                                                // page redirect name will be add
                    response.ActivationCode = activationCode.ToString();
                    response.Email = email;
                }
            }
            catch (Exception ex)
            {
                string error = string.Format($"Error Message: {ex.Message} \n Stack Trace: {ex.StackTrace}");
            }
            return response;
        }

        public async Task<UserResponseDto> RegisterUserAsync(UserRequestDto userDto)
        {
            var user = new User
            {
                Email = userDto.Email,
                FirstName = userDto.FirstName,
                MiddleName = userDto.MiddleName,
                LastName = userDto.LastName,
                DOB = userDto.DOB,
                Gender = userDto.Gender,
                PhoneNumber = userDto.PhoneNumber,
                VerificationCode = Guid.NewGuid().ToString(),
                PasswordHash = PasswordHasher.Hash(userDto.PasswordHash)
            };


            await _userRepository.CreateUserAsync(user);

            var verificationLink = $"https://yourapp.com/api/signup/verify/{user.VerificationCode}";
            //await _emailService.SendEmailAsync(user.Email, "Verify your account", $"Click here to verify: {verificationLink}");
           

            var responseDto = new UserResponseDto
            {
                Email = user.Email,
                FirstName = user.FirstName,
                MiddleName = user.MiddleName,
                LastName = user.LastName,
                Message = "Successfully Saved",
                VerificationCode = user.VerificationCode
            };
            return responseDto;
        }

        public async Task<ChangePasswordResponseDto> ChangePassword(ChangePasswordRequestDto requestDto)
        {
            var response = new ChangePasswordResponseDto();
            var currentPassword = PasswordHasher.Hash(requestDto.OldPassword);
            var newPassword = PasswordHasher.Hash(requestDto.NewPassword);
            var user = await _userRepository.GetByEmailAsync(requestDto.Email);
            if (currentPassword == newPassword)
            {
                response.Message = "New password cannot be same as old password.";
                return response;
            }
            
            if (user is null || !PasswordHasher.Verify(requestDto.OldPassword, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid Old Password");

            user.PasswordHash = newPassword;
            var token = _jwtToken.GenerateToken(user.Id, user.Email, true);
            _userRepository.UpdateUserAsync(user);
            //await _userRepository.UpdateEntityFieldsAsync(
            //        user.Id,
            //        new Dictionary<string, object>
            //        {
            //            { "PasswordHash", user.PasswordHash },
            //            { "LastPasswordDate", DateTime.Now }
            //        });
            response.AccessToken = token;
            response.Message = "Password successfully Change.";


            return response;
        }

        public async Task<ResetPasswordResponseDto> ResetPassword(ResetPasswordRequestDto request)
        {
            var response = new ResetPasswordResponseDto();
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null)
            {
                response.Email = request.Email;
                response.Message = "User doesn't exists";
                return response;
            }

            if (user.ActivationCode == request.ActivationCode && user.IsActive == true)
            {
                user.PasswordHash = PasswordHasher.Hash(request.Password);
                user.LastPasswordDate = DateTime.Now;//.ToString("MM/dd/yyyy hh:mm:ss");
                await _userRepository.UpdateUserAsync(user);
                //await _userRepository.UpdateEntityFieldsAsync(
                //    user.Id,
                //    new Dictionary<string, object>
                //    {
                //        { "PasswordHash", user.PasswordHash },
                //        { "LastPasswordDate", DateTime.Now }
                //    });

                response.Message = "Password successfully reset ";
            }

            return response;
        }

        public async Task<bool> VerifyUserAsync(string email, string verificationCode)
        {
            var user = await _userRepository.GetUserByVerificationCodeAsync(email, verificationCode);
            if (user == null) return false;

            user.IsVerified = true;
            await _userRepository.UpdateUserAsync(user);
            return true;
        }
        public async Task<User?> UploadProfilePhotoAsync(UploadImageRequestDto requestDto)
        {
            //Guid userId,
            var user = await _userRepository.GetByEmailAsync(requestDto.Email);
            if (user == null) return null;

            return await _userRepository.UploadProfilePhotoAsync(user, requestDto.ImageFile);
        }


    }
}
