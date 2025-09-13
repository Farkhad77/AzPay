using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.DTOs.EmailDTOs
{
    public class ConfirmEmailDto
    {
        public string Email { get; set; }
        public string OtpCode { get; set; }
    }

}
