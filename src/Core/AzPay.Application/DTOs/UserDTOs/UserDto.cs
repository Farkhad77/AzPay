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
        public string PersonalNO { get; set; }
        public decimal TradeBalance { get; set; }
        public DateTime? LastLoginDate { get; set; }
    }
}
