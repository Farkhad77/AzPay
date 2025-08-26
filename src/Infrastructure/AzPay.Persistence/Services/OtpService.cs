using AzPay.Application.Abstracts.Services;
using Microsoft.EntityFrameworkCore.Storage;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzPay.Persistence.Services
{
    public class OtpService : IOtpService
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly IEmailService _emailService;
        private readonly StackExchange.Redis.IDatabase _db;

        public OtpService(IConnectionMultiplexer redis, IEmailService emailService)
        {
            _redis = redis;
            _db = redis.GetDatabase();
            _emailService = emailService;
        }

        public async Task<string> GenerateOtpAsync(string email)
        {
            // 🔹 6 rəqəmli OTP
            var otp = new Random().Next(100000, 999999).ToString();

            // 🔹 Redis-ə yaz (30 saniyə expire)
            await _db.StringSetAsync($"otp:{email}", otp, TimeSpan.FromSeconds(30));

            // 🔹 Email ilə göndər
            await _emailService.SendEmailAsync(
                email,
                "Your OTP Code",
                $"<h3>Your OTP is: <b>{otp}</b></h3>",
                isHtml: true
            );

            return otp;
        }

        public async Task<bool> VerifyOtpAsync(string email, string otp)
        {
            var cachedOtp = await _db.StringGetAsync($"otp:{email}");
            if (cachedOtp.IsNullOrEmpty) return false;

            if (cachedOtp == otp)
            {
                // OTP düzgün → silinsin
                await _db.KeyDeleteAsync($"otp:{email}");
                return true;
            }

            return false;
        }
    }
}
