using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.UserDTOs
{
    public record class UserDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }   
        public string Email { get; set; }
    }
}
