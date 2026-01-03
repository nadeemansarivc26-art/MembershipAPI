using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Membership.Application.DTOs.Member
{
    public class ChangePasswordResponseDto
    {
        public string Message { get; set; }
        public string AccessToken { get; set; }

        public ChangePasswordResponseDto()
        {

        }
        public ChangePasswordResponseDto(string message, string accessToken)
        {
            Message = message;
            AccessToken = accessToken;
        }
    }
}
