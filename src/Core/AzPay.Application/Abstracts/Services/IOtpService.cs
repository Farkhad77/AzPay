using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Application.Abstracts.Services
{
    public interface IOtpService
    {

        Task GenerateOtpAsync(string userId,string email);
        Task<bool> VerifyOtpAsync(string otp, string userId);
    }
}
