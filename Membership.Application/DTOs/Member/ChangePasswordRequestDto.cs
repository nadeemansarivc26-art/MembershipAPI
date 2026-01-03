using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Membership.Application.DTOs.Member
{
    public class ChangePasswordRequestDto
    {
        public string Email { get; set; }
        public string AccessToken { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }

        public ChangePasswordRequestDto()
        {

        }

        public ChangePasswordRequestDto(string email, string accessToken, string oldPassword, string newPassword)
        {
            Email = email;
            AccessToken = accessToken;
            OldPassword = oldPassword;
            NewPassword = newPassword;
        }

    }
}
