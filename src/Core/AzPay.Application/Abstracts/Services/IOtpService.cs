using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Abstracts.Services
{
    public interface IOtpService
    {

        Task GenerateOtpByEmailAsync(string email);
        Task<bool> VerifyOtpByEmailAsync(string email, string otp);

        Task GenerateOtpByUserIdAsync(string userId);
        Task<bool> VerifyOtpByUserIdAsync(string userId, string otp);
    }
}
