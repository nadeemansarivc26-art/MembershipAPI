using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Membership.Application.DTOs
{
    public class UploadImageRequestDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public IFormFile ImageFile { get; set; }

        public UploadImageRequestDto()
        {

        }
        public UploadImageRequestDto(Guid id, string email, IFormFile photo)
        {
            Email = email;
            ImageFile = photo;
            Id = id;
        }
    }
}
